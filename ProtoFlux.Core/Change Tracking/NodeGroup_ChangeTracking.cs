using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public partial class NodeGroup
    {
        public event Action<NodeGroup> ChangeTrackingInvalidated;

        public bool ChangeTrackingBuilt { get; private set; }
        public bool ChangeTrackingDirty { get; private set; }
        public bool RequiresRebuild => ChangeTrackingDirty || !ChangeTrackingBuilt;
        public bool IgnoreChanges { get; set; }

        ChangeTrackingData changeTrackingData = new ChangeTrackingData();

        public void MarkChangeTrackingDirty()
        {
            if(!ChangeTrackingDirty)
            {
                ChangeTrackingDirty = true;

                ChangeTrackingInvalidated?.Invoke(this);
            }
        }

        public bool ContainsNestedGroup(NodeGroup group) => changeTrackingData.NestedGroups.Contains(group);

        public IReadOnlyList<ElementPath<INode>> ContinuousChanges => changeTrackingData.ContinuousChanges;
        public Dictionary<ElementPath<IOutput>, OrderedSet<ElementPath<INode>>>.KeyCollection ActiveChangeSources => changeTrackingData.ChangeListeners.Keys;

        bool CheckChangeTracking()
        {
            if (IgnoreChanges)
                return false;

            if (ChangeTrackingBuilt)
                return true;

            throw new InvalidOperationException($"Change tracking data is not built for group {this}");
        }

        public void OutputChanged(ElementPath<IOutput> output, HashSet<ElementPath<INode>> changedNodes)
        {
            if (!CheckChangeTracking())
                return;

            if (changeTrackingData.ChangeListeners.TryGetValue(output, out var nodes))
                foreach (var node in nodes)
                    changedNodes.Add(node);
        }

        public void OutputChanged(ElementPath<IOutput> output, SortedSet<ElementPath<INode>> changedNodes)
        {
            if (!CheckChangeTracking())
                return;

            if (changeTrackingData.ChangeListeners.TryGetValue(output, out var nodes))
                foreach (var node in nodes)
                    changedNodes.Add(node);
        }

        public void AllChanged(HashSet<ElementPath<INode>> changedNodes)
        {
            if (!CheckChangeTracking())
                return;

            foreach (var listeners in changeTrackingData.ChangeListeners)
                foreach (var node in listeners.Value)
                    changedNodes.Add(node);
        }

        public void AllChanged(SortedSet<ElementPath<INode>> changedNodes)
        {
            if (!CheckChangeTracking())
                return;

            foreach (var listeners in changeTrackingData.ChangeListeners)
                foreach (var node in listeners.Value)
                    changedNodes.Add(node);
        }

        public void RebuildChangeTrackingData()
        {
            if (!RequiresRebuild)
                return;

            // reset the built status
            ChangeTrackingBuilt = false;

            BuildChangeTrackingData(new ChangeTrackingBuildContext());
        }

        ChangeTrackingData BuildChangeTrackingData(ChangeTrackingBuildContext context)
        {
            if (!context.TryNestInto(this))
                return null;

            ChangeTrackingData data;

            // If the change tracking data is already built, it means we're building a copy of it, so allocate new one
            if (ChangeTrackingBuilt)
                data = new ChangeTrackingData();
            else
            {
                // reuse existing data to avoid unecessary allocations in case this is just being rebuilt
                // unless there is a recursion, which would lead to conflicts which require custom change tracking data
                // the same instance can be reused repeatedly (which should be much more common than infinite recursions)
                data = changeTrackingData;
                data.Clear();
            }

            var changeData = new Dictionary<IOutput, ChangeSourceInfo>();
            var changeInfos = new List<ChangeSourceInfo>();
            var nestedNodeData = new Dictionary<INestedNode, ChangeTrackingData>();
            var continuousNodes = new HashSet<INode>();

            // prebuild the nested node data first, it will have to be referenced when building change infos
            foreach (var runtime in runtimes)
                for (int i = 0; i < runtime.NodeCount; i++)
                {
                    var node = runtime.GetNodeGeneric(i);

                    if (!(node is INestedNode nested))
                        continue;

                    if (nested.TargetGroup == null)
                        continue;

                    // register the nestd group
                    data.NestedGroups.Add(nested.TargetGroup);

                    ChangeTrackingData nestedData;

                    if (nested.TargetGroup.ChangeTrackingBuilt && !context.ContainsCurrentlyProcessing(nested.TargetGroup))
                    {
                        // the data is already built and there is no infinite recursion, we can just use the prebuilt data
                        nestedData = nested.TargetGroup.changeTrackingData;
                    }
                    else
                    {
                        // the change tracking data is either not built yet or it contains any of the currently processing
                        // groups, meaning there's an infinite recursion. This will build a custom copy (and optionally save it)
                        // or return null in case we can't nest into this group
                        nestedData = nested.TargetGroup.BuildChangeTrackingData(context);
                    }

                    nestedNodeData.Add(nested, nestedData);

                    // if nestedData is null, then infinite recursion was found, just treat the node as passthrough node
                    if (nestedData != null)
                    {
                        // merged nested nodes
                        foreach (var group in nestedData.NestedGroups)
                            data.NestedGroups.Add(group);
                    }
                }

            // now trace the actual change data
            foreach (var runtime in runtimes)
            {
                // trace change data for exports
                for (int i = 0; i < runtime.DataExportsCount; i++)
                {
                    var export = runtime.GetValueExport(i);
                    data.ExportsInfo.Add(export, GetChangeInfo(export, changeData, nestedNodeData));
                }

                // trace change data for the nodes
                for (int i = 0; i < runtime.NodeCount; i++)
                {
                    var node = runtime.GetNodeGeneric(i);

                    if (node is INestedNode nested)
                    {
                        var nestedInfo = nestedNodeData[nested];

                        // it's a recursion, do not track anything for the nested copy
                        if (nestedInfo == null)
                            continue;

                        continuousNodes.Clear();

                        foreach (var continuous in nestedInfo.ContinuousChanges)
                            data.ContinuousChanges.Add(continuous.Nest(node));

                        // process all the listeners. First only do the continuous ones. This will prevent
                        // any nodes that end up being continuously changed due an import being continuously changed
                        // from still being registered with explicit changes afte
                        foreach (var listeners in nestedInfo.ChangeListeners)
                        {
                            if (!(listeners.Key.element.OwnerNode is DataImportNode))
                                continue;

                            var importSource = nested.GetImportSource(listeners.Key.element);

                            // nothing is plugged in
                            if (importSource == null)
                                continue;

                            var importChangeInfo = GetChangeInfo(importSource, changeData, nestedNodeData);

                            if (!importChangeInfo.continuous)
                                continue;

                            foreach (var target in listeners.Value)
                            {
                                data.ContinuousChanges.Add(target.Nest(node));

                                // must register all the targets that end up being continuously changed so
                                // we can prevent them form being registered later for explicit events
                                continuousNodes.Add(target.element);
                            }
                        }

                        // run again, now processing the explicit changes
                        foreach (var listeners in nestedInfo.ChangeListeners)
                        {
                            if (listeners.Key.element.OwnerNode is DataImportNode)
                            {
                                var importSource = nested.GetImportSource(listeners.Key.element);

                                // nothing is plugged in
                                if (importSource == null)
                                    continue;

                                var importChangeInfo = GetChangeInfo(importSource, changeData, nestedNodeData);

                                if (!importChangeInfo.ProducesChanges || importChangeInfo.continuous)
                                    continue;

                                foreach (var target in listeners.Value)
                                {
                                    if (continuousNodes.Contains(target.element))
                                        continue;

                                    // nest the target with all the sources that are within this node group
                                    // that come to the import
                                    var nestedTarget = target.Nest(node);

                                    foreach (var source in importChangeInfo.outputs)
                                        data.RegisterListener(source, nestedTarget);
                                }
                            }
                            else
                            {
                                // the source is inside of the nested node. Just copy them over, but wrap the sources appropriatelly 
                                var wrappedSource = listeners.Key.Nest(node);

                                foreach (var target in listeners.Value)
                                {
                                    if (continuousNodes.Contains(target.element))
                                        continue;

                                    data.RegisterListener(wrappedSource, target.Nest(node));
                                }
                            }
                        }
                    }
                    else
                    {
                        if (!node.ListensToChanges)
                            continue;

                        changeInfos.Clear();

                        // the node listens to changes, figure out what can produce them for it
                        for (int n = 0; n < node.InputCount; n++)
                        {
                            if (!node.IsInputListeningToChanges(n))
                                continue;

                            var source = node.GetInputSource(n);

                            if (source == null)
                                continue;

                            var changeInfo = GetChangeInfo(source, changeData, nestedNodeData);

                            // doesn't produce any changes at all, just ignore
                            if (!changeInfo.ProducesChanges)
                                continue;

                            // it's continuous, just add it to the continuous list, doesn't need to figure anything else
                            if (changeInfo.continuous)
                            {
                                changeInfos.Clear();
                                data.ContinuousChanges.Add(new ElementPath<INode>(node));
                                break;
                            }

                            // it produces changes, add it to the list. Registering listeners is deferred, because
                            // if any of the inputs are continuous, then the node will always be continuously updated
                            // and it shouldn't register any listeners at all
                            changeInfos.Add(changeInfo);
                        }

                        if (changeInfos.Count > 0)
                        {
                            foreach (var info in changeInfos)
                                foreach (var output in info.outputs)
                                    data.RegisterListener(output, new ElementPath<INode>(node));
                        }
                    }
                }
            }

            // nest out first. This will clear any conflicts as well (e.g. if conflict is node A that is used within itself,
            // then nesting out of A here will make it possible to save the change tracking data)
            context.NestOut(this);

            // if there are no conflicts, we can save the results
            if (!context.HasConflicts)
            {
                changeTrackingData = data;
                ChangeTrackingBuilt = true;
                ChangeTrackingDirty = false;
            }
            else if (changeTrackingData == data)
            {
                // since we were reusing the data, but can't save it, clear the saved data, since it's no longer valid
                // this can only happen if the data has been invalidated and then it gets rebuilt from something that has
                // infinite recursion of nested nodes
                changeTrackingData = new ChangeTrackingData();
            }

            data.Sort();

            return data;
        }

        ChangeSourceInfo GetChangeInfo(IOutput output, Dictionary<IOutput, ChangeSourceInfo> infos,
            Dictionary<INestedNode, ChangeTrackingData> nestedData)
        {
            if (infos.TryGetValue(output, out var info))
                return info;

            // not found, recursively find out the info from the inputs
            var node = output.OwnerNode;

            if (node is DataImportNode)
                info.Add(output);
            else if (node is INestedNode nested)
            {
                // try to get the nested data. If it doesn't exist, then the node is invalid - do not propagate any changes
                if (nestedData.TryGetValue(nested, out var nestedInfo))
                {
                    if (nestedInfo == null)
                    {
                        // treat the nested node as passthrough and just combine the inputs
                        CombineInputs(node, ref info, infos, nestedData);
                    }
                    else
                    {
                        // map the output to the export
                        var export = nested.GetTargetExport(output);
                        var changeInfo = nestedInfo.ExportsInfo[export];

                        if (changeInfo.continuous)
                            info = changeInfo; // it's just continuous, there's not much else to do
                        else if (changeInfo.ProducesChanges)
                        {
                            bool allocatedList = false;

                            // must translate the change info properly to target the right node and translate any imports
                            foreach (var sourceOutput in changeInfo.outputs)
                            {
                                if (sourceOutput.element.OwnerNode is DataImportNode)
                                {
                                    // it's an import, follow it through and figure out what's actually feeding it here
                                    var importSource = nested.GetImportSource(sourceOutput.element);

                                    // nothing is connected, can just skip
                                    if (importSource == null)
                                        continue;

                                    var importChangeInfo = GetChangeInfo(importSource, infos, nestedData);

                                    if (!info.Combine(importChangeInfo, ref allocatedList))
                                        break;
                                }
                                else
                                {
                                    // it's a change coming from inside of the nested group, just update the path appropriatelly
                                    // nesting, it into this specific instance
                                    info.Combine(sourceOutput.Nest(node), ref allocatedList);
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                var index = output.FindLinearOutputIndex();
                bool combineInputs = true;

                switch (node.GetOutputChangeType(index))
                {
                    case OutputChangeSource.Continuous:
                        info.SetContinuous();
                        // it's continuous, doesn't need to know more
                        combineInputs = false;
                        break;

                    case OutputChangeSource.Passthrough:
                        // nothing to do, just combine inputs
                        break;

                    case OutputChangeSource.Individual:
                        info.Add(output);
                        break;

                    default:
                        throw new NotImplementedException("Unsupported change source type");
                }

                if (combineInputs)
                    CombineInputs(node, ref info, infos, nestedData);
            }

            infos.Add(output, info);

            return info;
        }

        void CombineInputs(INode node, ref ChangeSourceInfo info,
            Dictionary<IOutput, ChangeSourceInfo> infos,
            Dictionary<INestedNode, ChangeTrackingData> nestedData)
        {
            bool listAllocated = false;

            for (int i = 0; i < node.InputCount; i++)
            {
                var source = node.GetInputSource(i);

                if (source == null)
                    continue;

                var changeInfo = GetChangeInfo(source, infos, nestedData);

                if (!info.Combine(changeInfo, ref listAllocated))
                    break;
            }
        }

        public string DebugChangeTrackingData() => changeTrackingData.ToString();
    }
}
