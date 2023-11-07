using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution
{
    public interface IExecutionNestedNode : INestedNode
    {
        new IExecutionRuntime TargetRuntime { get; }
        IOperation ResumeExecution(SyncResumption resumption, ExecutionContext context);
        Task<IOperation> ResumeAsyncExecution(AsyncResumption resumption, ExecutionContext context);
    }

    [NodeOverload("Core.Nest")]
    public class NestedNode<C> : VoidNode<C>, IExecutionNestedNode
        where C : ExecutionContext
    {
        static readonly Type _valueInputMapping = typeof(ValueInputMapping<>);
        static readonly Type _objectInputMapping = typeof(ObjectInputMapping<>);
        static readonly Type _valueOutputMapping = typeof(ValueOutputMapping<>);
        static readonly Type _objectOutputMapping = typeof(ObjectOutputMapping<>);

        abstract class InputMapping
        {
            public abstract void Map(ArgumentList inputList, IOutput output);
            public abstract void SetImport(int index, ExecutionRuntime<C> group, C context, int valueOffset, int objectOffset);
            public abstract void EvaluateInput(ExecutionRuntime<C> group, C context);
            public abstract void SetFromStack(int index, ExecutionRuntime<C> group, C context);
        }

        abstract class OutputMapping
        {
            public abstract void Map(OutputList outputList, IOutput output);
            public abstract void ExtractExport(int index, ExecutionRuntime<C> runtime, C context);
        }

        abstract class InputMapping<T> : InputMapping
        {

        }

        abstract class OutputMapping<T> : OutputMapping
        {

        }

        class ValueInputMapping<T> : InputMapping<T>
            where T : unmanaged
        {
            IInput<T> input;
            ValueOutput<T> import;

            public override void Map(ArgumentList inputList, IOutput output)
            {
                input = inputList.AddInput<T>();
                import = (ValueOutput<T>)output;
            }

            public override void SetImport(int index, ExecutionRuntime<C> group, C context, int valueOffset, int objectOffset)
            {
                group.SetValueImport<T>(index, context.ReadValue<T>(index, valueOffset), context);
            }

            public override void EvaluateInput(ExecutionRuntime<C> group, C context)
            {
                if (input.Source == null)
                    context.Values.Push<T>(default(T));
                else
                    group.EvaluateValueToStack<T>(input.Source, context);
            }

            public override void SetFromStack(int index, ExecutionRuntime<C> group, C context)
            {
                group.SetValueImport<T>(index, context.Values.Pop<T>(), context);
            }
        }

        class ObjectInputMapping<T> : InputMapping<T>
        {
            IInput<T> input;
            ObjectOutput<T> import;

            public override void Map(ArgumentList inputList, IOutput output)
            {
                input = inputList.AddInput<T>();
                import = (ObjectOutput<T>)output;
            }

            public override void SetImport(int index, ExecutionRuntime<C> group, C context, int valueOffset, int objectOffset)
            {
                group.SetObjectImport<T>(index, context.ReadObject<T>(index, objectOffset), context);
            }

            public override void EvaluateInput(ExecutionRuntime<C> group, C context)
            {
                if (input.Source == null)
                    context.Objects.Push<T>((default(T)));
                else
                    group.EvaluateObjectToStack<T>(input.Source, context);
            }

            public override void SetFromStack(int index, ExecutionRuntime<C> group, C context)
            {
                group.SetObjectImport<T>(index, context.Objects.Pop<T>(), context);
            }
        }

        class ValueOutputMapping<T> : OutputMapping<T>
            where T : unmanaged
        {
            ValueOutput<T> output;
            IOutput export;

            public override void Map(OutputList outputList, IOutput output)
            {
                this.output = outputList.AddValueOutput<T>();
                this.export = output;
            }

            public override void ExtractExport(int index, ExecutionRuntime<C> runtime, C context)
            {
                runtime.SetValue<T>(output, context.Values.Pop<T>(), context);
            }
        }

        class ObjectOutputMapping<T> : OutputMapping<T>
        {
            ObjectOutput<T> output;
            IOutput export;

            public override void Map(OutputList outputList, IOutput output)
            {
                this.output = outputList.AddObjectOutput<T>();
                this.export = output;
            }

            public override void ExtractExport(int index, ExecutionRuntime<C> runtime, C context)
            {
                runtime.SetObject<T>(output, context.Objects.Pop<T>(), context);
            }
        }

        public ExecutionRuntime<C> Target;

        NodeGroup INestedNode.TargetGroup => Target?.Group;
        NodeRuntime INestedNode.TargetRuntime => Target;
        IExecutionRuntime IExecutionNestedNode.TargetRuntime => Target;

        public override bool CanBeEvaluated => Operations.Count == 0 && Impulses.Count == 0;

        // If it has no impulses at all, it can be used purely in evaluation sequence, with all the inputs
        // pre-evaluated. Otherwise it will have to evaluate its inputs dynamically, because its outputs might be
        // evaluated from within an impulse that it fired, as well as just direct evaluation
        public override bool IsInputConditional(int index) => !CanBeEvaluated;

        public readonly ArgumentList Inputs;
        public readonly OutputList Outputs;
        public readonly MixedOperationList Operations;
        public readonly CallList Impulses;
        public readonly GlobalRefList GlobalRefs;

        public IOutput GetTargetExport(IOutput output)
        {
            if (Target == null)
                throw new InvalidOperationException("Cannot get exports when there's no target node group");

            var listOutput = (IListOutput)output;

            return Target.GetValueExport(listOutput.Index);
        }

        public IOutput GetImportSource(IOutput import)
        {
            if (Target == null)
                throw new InvalidOperationException("Cannot get imports when there's no target node group");

            var listOutput = (IListOutput)import;

            return Inputs.GetInputSource(listOutput.Index);
        }

        List<InputMapping> _inputMappings = new List<InputMapping>();
        List<OutputMapping> _outputMappings = new List<OutputMapping>();

        public void MapTarget()
        {
            if (Target == null)
                throw new ArgumentNullException(nameof(Target));

            Inputs.Clear();
            Outputs.Clear();
            Impulses.Clear();
            Operations.Clear();
            GlobalRefs.Clear();

            _inputMappings.Clear();
            _outputMappings.Clear();

            for (int i = 0; i < Target.DataImportsCount; i++)
            {
                var import = Target.GetImport(i);
                Type mappingType;
                Type importType = Target.GetImportType(i);

                switch (Target.GetImportDataClass(i))
                {
                    case DataClass.Value:
                        mappingType = _valueInputMapping.MakeGenericType(typeof(C), importType);
                        break;

                    case DataClass.Object:
                        mappingType = _objectInputMapping.MakeGenericType(typeof(C), importType);
                        break;

                    default:
                        throw new NotImplementedException("Unsupported data class");
                }

                var mapping = (InputMapping)Activator.CreateInstance(mappingType);
                mapping.Map(Inputs, import);
                _inputMappings.Add(mapping);
            }

            for (int i = 0; i < Target.DataExportsCount; i++)
            {
                var export = Target.GetValueExport(i);
                Type mappingType;

                switch (export.OutputDataClass)
                {
                    case DataClass.Value:
                        mappingType = _valueOutputMapping.MakeGenericType(typeof(C), export.OutputType);
                        break;

                    case DataClass.Object:
                        mappingType = _objectOutputMapping.MakeGenericType(typeof(C), export.OutputType);
                        break;

                    default:
                        throw new NotImplementedException("Unsupported data class");
                }

                var mapping = (OutputMapping)Activator.CreateInstance(mappingType);
                mapping.Map(Outputs, export);
                _outputMappings.Add(mapping);
            }

            for (int i = 0; i < Target.ImpulseExportCount; i++)
                Impulses.AddImpulse();

            for (int i = 0; i < Target.ImpulseImportsCount; i++)
            {
                if (Target.IsImpulseImportAsync(i))
                    Operations.AddAsyncOperation();
                else
                    Operations.AddSyncOperation();
            }

            for (int i = 0; i < Target.GlobalsCount; i++)
                Target.GetGlobal(i).AddMatchingTypeToList(GlobalRefs);
        }

        internal void EnterTargetFrame(C context)
        {
            var selfRuntime = (ExecutionRuntime<C>)context.CurrentRuntime;

            // Evaluate all the imports
            for (int i = 0; i < _inputMappings.Count; i++)
                _inputMappings[i].EvaluateInput(selfRuntime, context);

            Target.BeginStackFrame(context, this);

            // Assign all the imports
            for (int i = _inputMappings.Count - 1; i >= 0; i--)
                _inputMappings[i].SetFromStack(i, Target, context);

            context.PushImpulseExportHandler(OnImpulseExport);
        }

        internal void ExitTargetFrame(C context)
        {
            context.PopImpulseExportHandler();

            Target.RunEvaluation(context);

            FinishNestedFrame(context);
        }

        protected IOperation DoOperations(C context, int index)
        {
            EnterTargetFrame(context);

            // TODO!!! Make sure this is right type?
            Target.ExecuteSequence((ISyncOperation)Target.GetImpulseImport(index), context);

            return FinishOperations(context);
        }

        protected async Task<IOperation> DoOperationsAsync(C context, int index)
        {
            EnterTargetFrame(context);

            if (Target.IsImpulseImportAsync(index))
                await Target.ExecuteAsyncSequence(Target.GetImpulseImport(index), context);
            else
                Target.ExecuteSequence((ISyncOperation)Target.GetImpulseImport(index), context);

            return FinishOperations(context);
        }

        void OnGlobalRefsChanged<T>(int index, T value, C context)
        {
            if (!context.TryEnterRuntimeOnce(Target))
                return;

            EnterTargetFrame(context);

            Target.GetGlobal<T>(index).ValueChanged(value, context);

            ExitTargetFrame(context);

            context.ExitRuntimeOnce(Target);
        }

        internal void MapGlobals(IGlobalValue[] scopeGlobals, C context)
        {
            // The target runtime doesn't have any globals at all, no need to worry about mapping them!
            if (GlobalRefs.Count == 0)
                return;

            // We can only map the globals once for each runtime - if the runtime is recursed into itself
            // only the top-most instance gets the globals mapped
            if (!context.TryEnterRuntimeOnce(Target))
                return;

            // Create new array and map the nested globals
            var nestedGlobals = new IGlobalValue[GlobalRefs.Count];

            for (int i = 0; i < GlobalRefs.Count; i++)
            {
                var global = GlobalRefs.GetUntypedGlobalRef(i).UntypedGlobal;

                if (global == null)
                    continue;

                nestedGlobals[i] = scopeGlobals[global.Index];
            }

            EnterTargetFrame(context);

            Target.MapGlobalsInternal(nestedGlobals, context);

            ExitTargetFrame(context);

            context.ExitRuntimeOnce(Target);
        }

        IOperation FinishOperations(C context)
        {
            ExitTargetFrame(context);

            if (context.ImpulseExport >= 0)
            {
                var next = Impulses.GetImpulseTarget(context.ImpulseExport);

                context.ImpulseExport = -1;

                return next;
            }

            return null;
        }

        public IOperation ResumeExecution(SyncResumption resumption, ExecutionContext context)
        {
            var typedContext = (C)context;

            // Note that we do not actually enter the target frame - it's already been entered on the stack
            // We are just matching the existing stack frame and making sure we can resume the execution flow appropriatelly

            // We do however push impulse export handler, which is not captured as part of the context capture
            context.PushImpulseExportHandler(OnImpulseExport);

            Target.ResumeExecution(resumption, typedContext);

            // We finish up the operations. If there is an impulse export continuation, this passes it up
            return FinishOperations(typedContext);
        }

        public async Task<IOperation> ResumeAsyncExecution(AsyncResumption resumption, ExecutionContext context)
        {
            var typedContext = (C)context;

            // Note that we do not actually enter the target frame - it's already been entered on the stack
            // We are just matching the existing stack frame and making sure we can resume the execution flow appropriatelly

            // We do however push impulse export handler, which is not captured as part of the context capture
            context.PushImpulseExportHandler(OnImpulseExport);

            await Target.ResumeAsyncExecution(resumption, typedContext);

            // We finish up the operations. If there is an impulse export continuation, this passes it up
            return FinishOperations(typedContext);
        }

        internal int DoOnEachNode<T>(ExecutionNodeOperation<T, C> action, C context, bool cache, HashSet<NodeRuntime> walkedRuntimes)
            where T : INode
        {
            EnterTargetFrame(context);

            var count = Target.DoOnEachNode<T>(action, context, cache, walkedRuntimes);

            ExitTargetFrame(context);

            return count;
        }

        void OnImpulseExport(ExecutionContext context, int index)
        {
            var typedContext = (C)context;

            context.PopImpulseExportHandler();

            // Evaluate the exports at this point
            Target.RunEvaluation(typedContext);

            var previousFrame = context.ReturnToPreviousFrame();

            ExtractExports(typedContext);

            // Run the exported impulse
            Impulses.GetImpulse(index).Execute(context);

            // Step back into the frame and continue execution from there
            context.PushImpulseExportHandler(OnImpulseExport);
            context.StepIntoFrame(previousFrame);
        }

        protected override void ComputeOutputs(C context)
        {
            var existingLayout = context.stackLayout;

            EnterNestedFrame(context);

            Target.RunEvaluation(context);

            FinishNestedFrame(context);

            context.stackLayout = existingLayout;
        }

        void EnterNestedFrame(C context)
        {
            var _prevValueBottom = context.Values.Bottom;
            var _prevObjectBottom = context.Objects.Bottom;

            Target.BeginStackFrame(context, this);

            var valueDelta = context.Values.Bottom - _prevValueBottom;
            var objectDelta = context.Objects.Bottom - _prevObjectBottom;

            for (int i = 0; i < _inputMappings.Count; i++)
                _inputMappings[i].SetImport(i, Target, context, valueDelta, objectDelta);
        }

        void FinishNestedFrame(C context)
        {
            Target.EndStackFrame(context);

            ExtractExports(context);
        }

        void ExtractExports(C context)
        {
            var selfRuntime = (ExecutionRuntime<C>)context.CurrentRuntime;

            for (int i = _outputMappings.Count - 1; i >= 0; i--)
                _outputMappings[i].ExtractExport(i, selfRuntime, context);
        }

        public override string ToString() => $"Nested Node (Target: {Target?.Group?.Name}, Instance: {GetHashCode()})";
    }

    public static class NestedNodeHelper
    {
        public static NestedNode<C> AddNestedNode<C>(this ExecutionRuntime<C> runtime, ExecutionRuntime<C> target)
            where C : ExecutionContext
        {
            var node = runtime.AddNode<NestedNode<C>>();
            node.Target = target;
            node.MapTarget();
            return node;
        }
    }
}
