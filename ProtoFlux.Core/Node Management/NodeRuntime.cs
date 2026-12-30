using ProtoFlux.Runtimes.Execution;
using ProtoFlux.Runtimes.Execution.Nodes;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ProtoFlux.Core
{
    public abstract class NodeRuntime
    {
        public NodeGroup Group { get; private set; }
        public abstract int NodeCount { get; }
        public abstract INode AddNode(Type type);
        public abstract bool RemoveNode(INode node);
        public abstract int RemoveNodes(Predicate<INode> predicate);
        public abstract INode GetNodeGeneric(int index);
        public abstract void TranslateInputs(INode target, INode source, Dictionary<INode, INode> nodeReplacements = null, List<InsertedConversion> insertedConversions = null);
        public abstract void TranslateImpulses(INode target, INode source, Dictionary<INode, INode> nodeReplcements = null);
        public abstract void TranslateReferences(INode target, INode source, Dictionary<INode, INode> nodeReplacements = null);

        public abstract void SortNodesByIndex();

        internal abstract int ForeachNode<T>(NodeEnumerationAction<T> action, NodeEnumerationContext context, bool cache) where T : INode;

        internal void Init(NodeGroup group)
        {
            this.Group = group;

            importNode = new DataImportNode();
            importNode.Initialize(this, group.GetNodeAllocationIndex());

            exportNode = new ImpulseExportNode();
            exportNode.Initialize(this, group.GetNodeAllocationIndex());

            dataImports = new OutputList(importNode);
        }

        public abstract Type GetCompatibleNodeType(Type type);

        DataImportNode importNode;
        ImpulseExportNode exportNode;
        List<IOutput> dataExports = new List<IOutput>();
        OutputList dataImports;
        List<ImpulseImport> impulseImports = new List<ImpulseImport>();
        List<ImpulseExport> impulseExports = new List<ImpulseExport>();
        List<Global> globals = new List<Global>();

        #region DATA IMPORTS

        public int DataImportsCount => dataImports.Count;
        public ValueOutput<T> AddValueImport<T>() where T : unmanaged => dataImports.AddValueOutput<T>();
        public ObjectOutput<T> AddObjectImport<T>() => dataImports.AddObjectOutput<T>();
        public ValueOutput<T> GetValueImport<T>(int index) where T : unmanaged => dataImports.GetValueOutput<T>(index);
        public ObjectOutput<T> GetObjectImport<T>(int index) => dataImports.GetObjectOutput<T>(index);
        public IOutput GetImport(int index) => dataImports.GetOutput(index);
        public Type GetImportType(int index) => dataImports.GetOutputType(index);
        public DataClass GetImportDataClass(int index) => dataImports.GetOutputClass(index);

        #endregion

        #region DATA EXPORTS

        public int DataExportsCount => dataExports.Count;
        public IEnumerable<IOutput> DataExports => dataExports;
        public IOutput GetValueExport(int index) => dataExports[index];
        public void SetValueExport(int index, IOutput source) => dataExports[index] = source;

        public void AddExport(IOutput output) => dataExports.Add(output);
        public void RemoveExport(IOutput output) => dataExports.Remove(output);
        public void ClearValueExports() => dataExports.Clear();

        #endregion

        #region IMPULSE IMPORTS

        public int ImpulseImportsCount => impulseImports.Count;
        public void AddImpulseImport(IOperation operation, bool isAsync = false)
        {
            if (!isAsync && operation is IAsyncOperation)
                throw new ArgumentException("Cannot add async operation as sync impulse import");

            impulseImports.Add(new ImpulseImport(operation, isAsync));
        }
        public void AddSyncImpulseImport(ISyncOperation operation) => AddImpulseImport(operation, false);
        public void AddAsyncImpulseImport(IOperation operation) => AddImpulseImport(operation, true);
        public bool IsImpulseImportAsync(int index) => impulseImports[index].isAsync;
        public void RemoveImpulseImport(int index) => impulseImports.RemoveAt(index);
        public void SetImpulseImport(int index, IOperation operation, bool isAsync) => impulseImports[index] = new ImpulseImport(operation, isAsync);
        public void ClearImpulseImports() => impulseImports.Clear();
        public IOperation GetImpulseImport(int index) => impulseImports[index].target;

        #endregion

        #region IMPULSE EXPORTS

        public int ImpulseExportCount => impulseExports.Count;

        public ContinuationExport AddContinuationExport()
        {
            var export = new ContinuationExport(exportNode, impulseExports.Count);
            impulseExports.Add(export);
            return export;
        }

        public CallExport AddCallExport()
        {
            var export = new CallExport(exportNode, impulseExports.Count);
            impulseExports.Add(export);
            return export;
        }

        public AsyncCallExport AddAsyncCallExport()
        {
            var export = new AsyncCallExport(exportNode, impulseExports.Count);
            impulseExports.Add(export);
            return export;
        }

        public void ClearImpulseExports() => impulseExports.Clear();

        #endregion

        #region GLOBALS

        public int GlobalsCount => globals.Count;

        public Global<T> AddGlobal<T>(string name)
        {
            var global = new Global<T>(this, globals.Count, name);

            globals.Add(global);

            return global;
        }

        public Global GetGlobal(int index) => globals[index];
        public Global<T> GetGlobal<T>(int index) => (Global<T>)globals[index];

        public void ClearGlobals() => globals.Clear();

        #endregion

        public void RemapImportsAndExports(Dictionary<INode, INode> remappedNodes)
        {
            for (int i = 0; i < DataExportsCount; i++)
            {
                var export = GetValueExport(i);
                var remapped = export.RemapOutput(remappedNodes);

                if (remapped != export)
                    SetValueExport(i, remapped);
            }

            for (int i = 0; i < ImpulseImportsCount; i++)
            {
                var import = GetImpulseImport(i);
                var remapped = import.RemapTarget(remappedNodes);

                if (remapped != import)
                    SetImpulseImport(i, remapped, IsImpulseImportAsync(i));
            }
        }

        public static bool CanTargetRuntime(NodeRuntime ownerRuntime, CrossRuntimeInputAttribute inputCrossRuntime, IOutput source)
        {
            return CanTargetRuntime(ownerRuntime, inputCrossRuntime, source.OwnerNode.Runtime);
        }

        public static bool CanTargetRuntime(NodeRuntime ownerRuntime, CrossRuntimeInputAttribute inputCrossRuntime, NodeRuntime targetRuntime)
        {
            if (inputCrossRuntime == null)
                return targetRuntime == ownerRuntime;
            else
                return inputCrossRuntime.IsValidTargetRuntime(targetRuntime);
        }

        public static bool AreSameRuntimeTypes(NodeRuntime ownerRuntime, IOutput source) => AreSameRuntimeTypes(ownerRuntime, source?.OwnerNode?.Runtime);
        public static bool AreSameRuntimeTypes(NodeRuntime ownerRuntime, NodeRuntime targetRuntime) => ownerRuntime.GetType() == targetRuntime?.GetType();

        public override string ToString() => $"{GetType()} on {Group}";
    }

    public abstract class NodeRuntime<N> : NodeRuntime
        where N : class, INode
    {
        List<N> nodes = new List<N>();

        ConcurrentDictionary<Type, IList> cachedNodeTypes = new ConcurrentDictionary<Type, IList>();
        List<IExecutionNestedNode> cachedNestedNodes;

        public static bool IsCompatibleNodeType(Type type) => typeof(N).IsAssignableFrom(type);

        public override int NodeCount => nodes.Count;
        public IEnumerable<N> Nodes => nodes;
        public N GetNode(int index) => nodes[index];

        public override INode GetNodeGeneric(int index) => nodes[index];

        public void AddNode(N node)
        {
            if (node.Runtime != null)
                throw new InvalidOperationException("Node already belongs to a runtime and cannot be added");

            node.Initialize(this, Group.GetNodeAllocationIndex());

            nodes.Add(node);
        }

        public T AddNode<T>()
            where T : N, new()
        {
            var node = new T();

            AddNode(node);

            return node;
        }

        public override INode AddNode(Type type)
        {
            type = GetCompatibleNodeType(type);

            if (type == null)
                throw new ArgumentException($"Node of type {type} is not compatible with runtime {this}");

            var node = (N)Activator.CreateInstance(type);
            node.Initialize(this, Group.GetNodeAllocationIndex());

            nodes.Add(node);
            return node;
        }

        public override bool RemoveNode(INode node)
        {
            if (nodes.Remove((N)node))
            {
                node.Dispose();
                return true;
            }

            return false;
        }
        public override int RemoveNodes(Predicate<INode> predicate)
        {
            foreach (var node in nodes)
                if (predicate(node))
                    node.Dispose();

            return nodes.RemoveAll(predicate);
        }

        public override void SortNodesByIndex()
        {
            nodes.Sort((a, b) => a.IndexInGroup.CompareTo(b.IndexInGroup));
        }

        public override Type GetCompatibleNodeType(Type type)
        {
            if (IsCompatibleNodeType(type))
                return type;

            return null;
        }

        public ConnectionResult ConnectInput(INode node, string inputName, IOutput source, bool overload = true, bool explicitCast = false, bool allowMergingGroups = false)
        {
            var metadata = node.Metadata;
            var inputData = metadata.GetInputByName(inputName);

            return ConnectInput(node, new ElementRef(inputData.Index), source, overload, explicitCast, allowMergingGroups);
        }

        public ConnectionResult ConnectListInput(INode node, string listName, int inputIndex, IOutput source, bool overload = true, bool explicitCast = false, bool allowMergingGroups = false)
        {
            var metadata = node.Metadata;
            var listData = metadata.GetInputListByName(listName);

            return ConnectInput(node, new ElementRef(listData.Index, inputIndex), source, overload, explicitCast, allowMergingGroups);
        }

        public ConnectionResult ConnectListInput(INode node, string listName, IOutput source, bool overload = true, bool explicitCast = false, bool allowMergingGroups = false)
        {
            var metadata = node.Metadata;
            var listData = metadata.GetInputListByName(listName);

            return ConnectInput(node, new ElementRef(listData.Index, -1), source, overload, explicitCast, allowMergingGroups);
        }

        public ConnectionResult ConnectInput(INode node, ElementRef input, IOutput source, bool overload = true, bool explicitCast = false, bool allowMergingGroups = false)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            if (node.Runtime != this)
                throw new InvalidOperationException($"Node {node} does not belong to runtime: {this}");

            var metadata = node.Metadata;

            Type inputType;
            string inputName;
            CrossRuntimeInputAttribute inputCrossRuntime;

            if (input.IsDynamic)
            {
                var data = metadata.DynamicInputs[input.listIndex];

                inputType = data.TypeConstraint;
                inputName = data.Name;
                inputCrossRuntime = data.CrossRuntime;
            }
            else
            {
                var data = metadata.FixedInputs[input.index];

                inputType = data.InputType;
                inputName = data.Name;
                inputCrossRuntime = data.CrossRuntime;
            }

            // Special handling for inputs that are references to nodes
            if(inputType.IsInterface && inputType.GetInterface(typeof(INode).Name) != null && !typeof(INode).IsAssignableFrom(source.OutputType))
            {
                // It expects a node reference. Check if it's convertible
                var sourceNode = source.OwnerNode;

                var matchingInterface = sourceNode.GetType().GetInterfaces().FirstOrDefault(t =>
                {
                    if (t == inputType)
                        return true;

                    if (inputType.IsGenericType && t.IsGenericType)
                        return t.GetGenericTypeDefinition() == inputType.GetGenericTypeDefinition();

                    return false;
                });

                if(matchingInterface != null)
                {
                    // inject ReferenceToObject node
                    var refToOutput = AddNode(typeof(ReferenceToOutput<>).MakeGenericType(matchingInterface));

                    var result = ConnectInput(node, input, (IOutput)refToOutput, overload, explicitCast, allowMergingGroups);

                    if(result.connected)
                    {
                        refToOutput.SetReferenceTarget(0, sourceNode);

                        // combine the results
                        return result.AddInsertedConversion(new InsertedConversion(refToOutput, node, input));
                    }
                    else
                    {
                        // Cleanup the added node
                        RemoveNode(refToOutput);

                        return result;
                    }
                }
            }

            if (source.OutputType == inputType)
            {
                if (CanTargetRuntime(this, inputCrossRuntime, source))
                {
                    node.SetInputSource(input, source);
                    return ConnectionResult.Success;
                }
                else if(allowMergingGroups && AreSameRuntimeTypes(this, source))
                {
                    node.SetInputSource(input, source);
                    return ConnectionResult.Success;
                }
                else
                    return ConnectionResult.Failed($"Target is in a different runtime that cannot be cross targetted.");
            }

            if (overload)
            {
                // must find overload
                var connections = NodeConnections.GetFromNode(node);
                connections.SetInput(input, inputName, source.OutputType, source.OwnerNode.Runtime);

                var overloadContext = new NodeOverloadContext(Group, this);

                var overloadResult = overloadContext.TryOverload(node, connections, allowMergingGroups);

                if (overloadResult.IsSuccess)
                {
                    if (overloadContext.OverloadedAnyNodes)
                    {
                        overloadContext.SwapNodes();
                        node = overloadContext.GetSwappedNode(node);
                    }
                }
                else
                {
                    // Try connecting without overloading
                    var directConnectResult = ConnectInput(node, input, source, false, explicitCast, allowMergingGroups);

                    if (directConnectResult.connected)
                        return directConnectResult;

                    return ConnectionResult.Failed($"Failed to overload or connect directly.\nOverload failure reason: {overloadResult.failReason}\n" +
                        $"Direct connection failure reason: {directConnectResult.failReason}");
                }

                // Connect using name, since indexes could be different for the overload
                ConnectionResult result;

                if (input.IsDynamic)
                    result = ConnectListInput(node, inputName, input.index, source, false, explicitCast, allowMergingGroups);
                else
                    result = ConnectInput(node, inputName, source, false, explicitCast, allowMergingGroups);

                if (!result.connected)
                    return result;

                if (overloadContext.OverloadedAnyNodes)
                    result = result.Combine(ConnectionResult.Overload(overloadContext));

                return result;
            }
            else if (source.OutputType.IsNullable() &&
                Nullable.GetUnderlyingType(source.OutputType) == inputType)
            {
                // try to unpack nullable
                var unpackNullableType = GetCompatibleNodeType(typeof(UnpackNullable<>)).MakeGenericType(inputType);

                if (unpackNullableType != null)
                {
                    var unpackNullable = AddNode(unpackNullableType);

                    node.SetInputSource(input, unpackNullable.GetOutput(0));
                    unpackNullable.SetInputSource(0, source);

                    return ConnectionResult.Conversion(new InsertedConversion(unpackNullable, node, input));
                }
            }
            else if (inputType.IsNullable() &&
                Nullable.GetUnderlyingType(inputType) == source.OutputType)
            {
                // try to pack nullable
                var packNullableType = GetCompatibleNodeType(typeof(PackNullable<>)).MakeGenericType(source.OutputType);

                // TODO: This doesn't work, but for the PackNullable<T> preferrably we'd be able to also create a value input for the HasValue bool...
                //var valueInputType = GetCompatibleNodeType(typeof(ExternalValueInput<,>)).MakeGenericType(typeof(bool));

                if (packNullableType != null)
                {
                    var packNullable = AddNode(packNullableType);

                    node.SetInputSource(input, packNullable.GetOutput(0));
                    packNullable.SetInputSource(0, source);

                    return ConnectionResult.Conversion(new InsertedConversion(packNullable, node, input));
                }
            }
            else if (TypeHelper.CanImplicitlyConvertTo(source.OutputType, inputType) || 
                (explicitCast && TypeHelper.CanExplicitlyConvertTo(source.OutputType, inputType)))
            {
                // try to cast
                var castNodeType = CastHelper.GetCastNode(source.OutputType, inputType, this);

                if (castNodeType != null)
                {
                    var castNode = AddNode(castNodeType);

                    node.SetInputSource(input, (IOutput)castNode);
                    castNode.SetInputSource(0, source);

                    return ConnectionResult.Conversion(new InsertedConversion((ICast)castNode, node, input));
                }
            }

            return ConnectionResult.Failed($"Failed to find overload. Overload search enabled: {overload}");
        }

        public ConnectionResult SetReference(INode node, string referenceName, INode target, bool overload = true)
        {
            var metadata = node.Metadata;
            var referenceData = metadata.GetReferenceByName(referenceName);

            return SetReference(node, referenceData.Index, target, overload);
        }

        public ConnectionResult SetReference(INode node, int referenceIndex, INode target, bool overload = true, bool allowMergingGroups = false)
        {
            var metadata = node.Metadata;
            var referenceData = metadata.FixedReferences[referenceIndex];

            if (node.TrySetReferenceTarget(referenceIndex, target))
                return ConnectionResult.Success;

            if (overload)
            {
                var connections = NodeConnections.GetFromNode(node);
                connections.SetReference(referenceData.Name, target.GetType(), target.Runtime);

                var overloadContext = new NodeOverloadContext(Group, this);

                var overloadResult = overloadContext.TryOverload(node, connections, allowMergingGroups);

                if (overloadResult.IsSuccess)
                {
                    overloadContext.SwapNodes();
                    node = overloadContext.GetSwappedNode(node);
                }
                else
                    return ConnectionResult.Failed("Failed to overload: " + overloadResult.failReason);

                var result = SetReference(node, referenceData.Name, target, false);

                if (overloadContext.OverloadedAnyNodes)
                    result = result.Combine(ConnectionResult.Overload(overloadContext));

                return result;
            }

            return ConnectionResult.Failed($"Failed overload. Overload enabled: {overload}");
        }

        public override void TranslateInputs(INode target, INode source, Dictionary<INode, INode> remappedNodes = null, List<InsertedConversion> insertedCasts = null)
        {
            var sourceMetadata = source.Metadata;
            var targetMetadata = target.Metadata;

            for (int i = 0; i < sourceMetadata.FixedInputCount; i++)
            {
                var inputSource = source.GetInputSource(i);

                if (inputSource == null)
                    continue;

                var inputName = sourceMetadata.FixedInputs[i].Name;
                var targetInput = targetMetadata.GetInputByName(inputName);

                if (targetInput == null)
                    continue;

                inputSource = inputSource.RemapOutput(remappedNodes).SkipImplicitCasts();

                var result = ConnectInput(target, new ElementRef(targetInput.Index), inputSource, false, false);

                if (result.conversions != null)
                    insertedCasts?.AddRange(result.conversions);
            }

            for (int i = 0; i < sourceMetadata.DynamicInputCount; i++)
            {
                var sourceList = source.GetInputList(i);
                var sourceListName = source.GetInputListName(i);

                var targetListData = targetMetadata.GetInputListByName(sourceListName);

                // there's no matching list, skip
                if (targetListData == null)
                    continue;

                var targetList = target.GetInputList(targetListData.Index);

                targetList.Clear();

                for (int j = 0; j < sourceList.Count; j++)
                {
                    var inputSource = sourceList.GetInputSource(j);

                    inputSource = inputSource.RemapOutput(remappedNodes).SkipImplicitCasts();

                    if (inputSource != null)
                    {
                        var result = ConnectInput(target, new ElementRef(targetListData.Index, -1), inputSource, false);

                        if (result.conversions != null)
                            insertedCasts?.AddRange(result.conversions);
                    }
                    else
                        target.GetInputList(targetListData.Index).AddInput(null);
                }
            }
        }

        public override void TranslateImpulses(INode target, INode source, Dictionary<INode, INode> remappedNodes = null)
        {
            var sourceMetadata = source.Metadata;
            var targetMetadata = target.Metadata;

            for (int i = 0; i < source.FixedImpulseCount; i++)
            {
                var impulseTarget = source.GetImpulseTarget(i);

                if (impulseTarget == null)
                    continue;

                var impulseName = sourceMetadata.FixedImpulses[i].Name;
                var targetImpulse = targetMetadata.GetImpulseByName(impulseName);

                if (targetImpulse == null)
                    continue;

                impulseTarget = impulseTarget.RemapTarget(remappedNodes);

                target.SetImpulseTarget(targetImpulse.Index, impulseTarget);
            }

            for (int i = 0; i < source.DynamicImpulseCount; i++)
            {
                var sourceList = source.GetImpulseList(i);
                var sourceListName = source.GetImpulseListName(i);

                var targetListData = targetMetadata.GetImpulseListByName(sourceListName);

                // there's no matching list, skip
                if (targetListData == null)
                    continue;

                var targetList = target.GetImpulseList(targetListData.Index);

                targetList.Clear();

                for (int j = 0; j < sourceList.Count; j++)
                {
                    var sourceTarget = sourceList.GetImpulseTarget(j);

                    sourceTarget = sourceTarget.RemapTarget(remappedNodes);

                    targetList.AddImpulse(sourceTarget);
                }
            }
        }

        public override void TranslateReferences(INode target, INode source, Dictionary<INode, INode> remappedNodes = null)
        {
            var targetMetadata = target.Metadata;

            for (int i = 0; i < source.FixedReferenceCount; i++)
            {
                var referenceTarget = source.GetReferenceTarget(i);

                if (referenceTarget == null)
                    continue;

                var referenceName = source.GetReferenceName(i);
                var targetReference = targetMetadata.GetReferenceByName(referenceName);

                if (remappedNodes != null && remappedNodes.TryGetValue(referenceTarget, out var replacement))
                    referenceTarget = replacement;

                target.TrySetReferenceTarget(targetReference.Index, referenceTarget);
            }
        }

        public IEnumerable<IExecutionNestedNode> GetNestedNodes(bool cache)
        {
            if (cache)
            {
                if (cachedNestedNodes == null)
                    cachedNestedNodes = Nodes.OfType<IExecutionNestedNode>().ToList();

                return cachedNestedNodes;
            }
            else
                return Nodes.OfType<IExecutionNestedNode>();
        }

        public IEnumerable<T> GetNodesOfType<T>(bool cache)
            where T : INode
        {
            if (cache)
            {
                var type = typeof(T);

                if (cachedNodeTypes.TryGetValue(type, out var list))
                    return (IEnumerable<T>)list;

                var typedList = Nodes.OfType<T>().ToList();

                cachedNodeTypes.TryAdd(type, typedList);

                return typedList;
            }
            else
                return Nodes.OfType<T>();
        }

        internal override int ForeachNode<T>(NodeEnumerationAction<T> action, NodeEnumerationContext context, bool cache)
        {
            int count = 0;

            foreach (var node in GetNodesOfType<T>(cache))
            {
                action(node, context);
                count++;
            }

            foreach(var nested in GetNestedNodes(cache))
            {
                // try entering the nested node and enumerating there
                if (context.TryEnterNestedNode(nested))
                {
                    count += ((NodeRuntime)nested.TargetRuntime).ForeachNode<T>(action, context, cache);
                    context.ExitNestedNode(nested);
                }
            }

            return count;
        }

        protected void ClearQueryCaches() => cachedNodeTypes.Clear();
    }
}
