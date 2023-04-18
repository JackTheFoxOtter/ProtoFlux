using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ProtoFlux.Core;
using ProtoFlux.Runtimes.Execution;

namespace ProtoFlux.Runtimes.DSP
{
    public abstract class DSP_Runtime<TNode,TContext,TBuffer,TBuildContext,TSequence,TAction,TExecutionContext> : NodeRuntime<TNode>, IExecutionRuntimeInterop
        where TNode : class, IDSP_Node<TBuffer, TContext>
        where TContext : DSP_Context<TBuffer, TContext>
        where TBuffer : DSP_Buffer
        where TBuildContext : DSP_BuildContext<TNode, TSequence, TContext, TBuffer, TAction>, new()
        where TSequence : DSP_Sequence<TNode, TSequence, TContext, TBuffer, TAction>, new()
        where TAction : DSP_Action<TNode, TSequence, TContext, TBuffer, TAction>
        where TExecutionContext : ProtoFlux.Runtimes.Execution.ExecutionContext
    {
        public ExecutionRuntime<TExecutionContext> ExecutionRuntime { get; set; }

        public bool InputNodesMustBeLocal => true;

        public async Task<TBuffer> Process(IOutput output, TContext context)
        {
            TBuffer result = null;
            context.ResultHandler = (index, buffer) => result = buffer;

            await Process(new List<IOutput> { output }, context).ConfigureAwait(false);

            return result;
        }

        public async Task Process(List<IOutput> outputs, TContext context)
        {
            var buildContext = new TBuildContext();
            var executionContext = (TExecutionContext)context.ExecutionContext;

            ExecutionRuntime.BeginStackFrame(executionContext);

            buildContext.Collect(outputs, context.ExecutionContext);

            // pre-evaluate all the execution entry points. This is necessary, because the DSP execution
            // runs from multiple threads, so no more evaluations can be done on the root execution context
            foreach(var node in buildContext.CollectedNodes)
            {
                if (!node.HasExecutionEntryPoints)
                    continue;

                var metadata = node.Metadata;

                for(int i = 0; i < metadata.FixedInputCount; i++)
                    if(metadata.FixedInputs[i].CrossRuntime is ExecutionInputAttribute)
                    {
                        var source = node.GetInputSource(i);

                        if (source != null)
                            ExecutionRuntime.EnsureEvaluated(source, executionContext);
                    }

                for (int i = 0; i < metadata.DynamicInputCount; i++)
                    if (metadata.DynamicInputs[i].CrossRuntime is ExecutionInputAttribute)
                    {
                        var list = node.GetInputList(i);

                        for (int j = 0; j < list.Count; j++)
                        {
                            var source = list.GetInputSource(j);

                            if (source != null)
                                ExecutionRuntime.EnsureEvaluated(source, executionContext);
                        }
                    }
            }

            await buildContext.Execute(context).ConfigureAwait(false);

            ExecutionRuntime.EndStackFrame((TExecutionContext)context.ExecutionContext);
        }
    }
}
