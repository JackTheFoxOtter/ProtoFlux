using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public readonly struct OverloadResult
    {
        public bool IsSuccess => failReason == null;

        public readonly string failReason;

        OverloadResult(string errorReason)
        {
            this.failReason = errorReason;
        }

        public static OverloadResult Success => new OverloadResult(null);
        public static OverloadResult Fail(string reason) => new OverloadResult(reason);
    }

    public class NodeOverloadContext
    {
        public NodeGroup Group { get; private set; }
        public NodeRuntime Runtime { get; private set; }

        Dictionary<INode, Type> overloads = new Dictionary<INode, Type>();
        Dictionary<INode, INode> swappedNodes = new Dictionary<INode, INode>();
        HashSet<INode> affectedEvaluatingNodes = new HashSet<INode>();
        HashSet<INode> affectedImpulsingNodes = new HashSet<INode>();
        List<InsertedConversion> insertedCasts = new List<InsertedConversion>();
        NodeQueryAcceleration query;

        public bool OverloadedAnyNodes => overloads.Count > 0;

        public IEnumerable<KeyValuePair<INode, Type>> Overloads => overloads;
        public IEnumerable<KeyValuePair<INode, INode>> SwappedNodes => swappedNodes;
        public IEnumerable<INode> AffectedEvaluatingNodes => affectedEvaluatingNodes;
        public IEnumerable<INode> AffectedImpulsingNodes => affectedImpulsingNodes;
        public List<InsertedConversion> InsertedCasts => insertedCasts;

        public INode GetSwappedNode(INode sourceNode) => swappedNodes[sourceNode];

        public NodeOverloadContext(NodeGroup group, NodeRuntime runtime)
        {
            this.Group = group;
            this.Runtime = runtime;
        }

        public OverloadResult TryOverload(INode node, NodeConnections connections, bool allowMergingGroups = false)
        {
            var context = new OverloadSearchContext(connections, Runtime, allowMergingGroups);
            var overload = NodeOverloadHelper.FindOverload(node.Overload, node.GetType(), context);

            if (overload == null)
                return OverloadResult.Fail("No overload found");

            // Overload is the same as current type, no need to swap
            if (overload == node.GetType())
                return OverloadResult.Success;

            // Overload found! Register it and then figure out which nodes are affected by this recursively
            overloads[node] = overload;

            if (query == null)
                query = new NodeQueryAcceleration(Group);

            foreach(var referencingNode in query.GetEvaluatingNodes(node))
            {
                var modifiedConnections = GetModifiedConnections(referencingNode);

                if (modifiedConnections == null)
                {
                    // we still need to update the inputs on this node to the new overload afterwards
                    affectedEvaluatingNodes.Add(referencingNode);
                    continue;
                }

                // Do not allow merging groups on any referencing nodes - this would mean that somehow the group has
                // nodes that belong to different groups, which is an error. When merging groups, only the initial node
                // that is being connected to can belong to a different group - the new connection will bridge the new nodes
                var overloadResult = TryOverload(referencingNode, modifiedConnections, false);

                if (!overloadResult.IsSuccess)
                    return OverloadResult.Fail($"Failed to overload referencing node: {referencingNode}. Inner reason: " + overloadResult.failReason);
            }

            // managed to overload all nested stuff successfully
            return OverloadResult.Success;
        }

        public void SwapNodes()
        {
            // Add all the nodes first, it's necessary to remap other nodes
            foreach(var overload in Overloads)
            {
                var node = Runtime.AddNode(overload.Value);
                swappedNodes.Add(overload.Key, node);

                // copy the layout for dynamic structures of the node
                node.CopyDynamicOutputLayout(overload.Key);
                node.CopyDynamicOperationLayout(overload.Key);
            }

            // Remap all the inputs and outputs
            foreach (var pair in swappedNodes)
            {
                Runtime.TranslateInputs(pair.Value, pair.Key, swappedNodes, insertedCasts);
                Runtime.TranslateImpulses(pair.Value, pair.Key, swappedNodes);
                Runtime.TranslateReferences(pair.Value, pair.Key, swappedNodes);

                foreach(var impulsingNode in query.GetImpulsingNodes(pair.Key))
                {
                    if (swappedNodes.ContainsKey(impulsingNode))
                        continue;

                    affectedImpulsingNodes.Add(impulsingNode);
                }
            }

            affectedEvaluatingNodes.RemoveWhere(n => swappedNodes.ContainsKey(n));

            // Update any other affected nodes that are evaluating any nodes that were swapped
            foreach(var node in affectedEvaluatingNodes)
            {
                for(int i = 0; i < node.InputCount; i++)
                {
                    var source = node.GetInputSource(i);
                    var remapped = source.RemapOutput(swappedNodes);

                    if (remapped != source)
                        node.SetInputSource(i, remapped);
                }
            }

            // Update any nodes that are impulsing any of the swapped nodes
            foreach(var node in affectedImpulsingNodes)
            {
                for(int i = 0; i < node.ImpulseCount; i++)
                {
                    var source = node.GetImpulseTarget(i);

                    if (source == null)
                        continue;

                    var remapped = source.RemapTarget(swappedNodes);

                    if (remapped != source)
                        node.SetImpulseTarget(i, remapped);
                }
            }

            // Remap exports and imports
            Runtime.RemapImportsAndExports(swappedNodes);

            // Delete original nodes
            Runtime.RemoveNodes(n => swappedNodes.ContainsKey(n));
        }

        NodeConnections GetModifiedConnections(INode node)
        {
            var connections = NodeConnections.GetFromNode(node);

            bool connectionsModified = false;

            // modify the connections based on the overloads
            for(int i = 0; i < node.FixedInputCount; i++)
            {
                var source = node.GetInputSource(i);

                if (source == null || source.OwnerNode is DataImportNode)
                    continue;

                // if the source is one of the nodes that got overloaded, swap the types appropriatelly
                var overloadedType = GetOverloadedType(source);

                if (overloadedType == null)
                    continue;

                if (connections.SetInput(node.GetInputName(i), overloadedType, source.OwnerNode.Runtime))
                    connectionsModified = true;
            }

            for(int i = 0; i < node.DynamicInputCount; i++)
            {
                var list = node.GetInputList(i);

                for(int j = 0; j < list.Count; j++)
                {
                    var source = list.GetInputSource(j);

                    if (source == null || source.OwnerNode is DataImportNode)
                        continue;

                    var overloadedType = GetOverloadedType(source);

                    if (overloadedType == null)
                        continue;

                    if (connections.SetListInput(node.GetInputListName(i), j, overloadedType, source.OwnerNode.Runtime))
                        connectionsModified = true;
                }
            }

            // nothing was modified
            if (!connectionsModified)
                return null;

            return connections;
        }

        public Type GetOverloadedType(INode node)
        {
            if (overloads.TryGetValue(node, out var type))
                return type;

            return null;
        }

        Type GetOverloadedType(IOutput source)
        {
            if (overloads.TryGetValue(source.OwnerNode, out var overload))
            {
                var metadata = NodeMetadataHelper.GetMetadata(overload);

                source.FindOutputIndex(out var index, out var listIndex);

                if (listIndex < 0)
                    return metadata.FixedOutputs[index].OutputType;
                else
                    return metadata.DynamicOutputs[listIndex].TypeConstraint;
            }

            return null;
        }
    }
}
