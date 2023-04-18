using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ProtoFlux.Core;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;

namespace ProtoFlux.Runtimes.DSP
{
    public abstract class DSP_BuildContext
    {
        public ExecutionContext ExecutionContext { get; protected set; }
    }

    public abstract class DSP_BuildContext<TNode, TSequence, TContext, TBuffer, TAction> : DSP_BuildContext
        where TNode : class, IDSP_Node<TBuffer, TContext>
        where TSequence : DSP_Sequence<TNode, TSequence, TContext, TBuffer, TAction>, new()
        where TContext : DSP_Context<TBuffer, TContext>
        where TBuffer : DSP_Buffer
        where TAction : DSP_Action<TNode, TSequence, TContext, TBuffer, TAction>
    {
        Dictionary<TNode, TSequence> nodes = new Dictionary<TNode, TSequence>();
        List<TSequence> rootSequences = new List<TSequence>();

        TaskCompletionSource<bool> completion;
        DSP_ResultHandler<TBuffer> resultHandler;
        int outputCount;
        int remainingOutputs;

        public Dictionary<TNode, TSequence>.KeyCollection CollectedNodes => nodes.Keys;

        public void Collect(List<IOutput> outputs, ExecutionContext executionContext)
        {
            try
            {
                ExecutionContext = executionContext;

                for (int i = 0; i < outputs.Count; i++)
                {
                    var node = outputs[i].OwnerNode as TNode;

                    if (node == null)
                        throw new ArgumentException($"Output's owner node isn't node of type {typeof(TNode)}");

                    if (!nodes.TryGetValue(node, out var sequence))
                        sequence = Collect(node);

                    sequence.RegisterResultDependency(outputs[i], i);
                }

                outputCount = outputs.Count;
            }
            finally
            {
                ExecutionContext = null;
            }
        }

        TSequence Collect(TNode node)
        {
            if (nodes.TryGetValue(node, out var existingSequence))
                return existingSequence;

            TSequence lastSequence = null;
            int lastSequenceInputIndex = -1;
            IOutput lastSequenceOutput = null;
            bool createdNewSequence = false;

            void AddSequence(TSequence sequence, IOutput output, int inputIndex)
            {
                if(createdNewSequence || output.OwnerNode != sequence.LastNode || lastSequence != null)
                {
                    // in case this is not the first collected sequence (meaning this node consumes multiple)
                    // or the source node isn't the last in the sequence (meaning this node branches off it)
                    // start a new sequence and add the existing one as dependencies

                    if(!createdNewSequence)
                    {
                        createdNewSequence = true;

                        // the sequence wasn't created yet, make here
                        var newSequence = new TSequence();

                        if(lastSequence != null)
                            lastSequence.RegisterDependency(lastSequenceOutput, lastSequenceInputIndex, newSequence);

                        lastSequence = newSequence;
                    }

                    sequence.RegisterDependency(output, inputIndex, lastSequence);
                }
                else
                {
                    // it's the first sequence encountered and this node would go at the end of it, so just store it for now
                    // another sequence might come later, at which point this node would be start of a new sequence and this one
                    // just becomes a dependency
                    lastSequence = sequence;
                    lastSequenceInputIndex = inputIndex;
                    lastSequenceOutput = output;
                }
            }

            Span<bool> conditionalDependencies = stackalloc bool[node.InputBufferCount];

            // collect conditional inputs next
            node.Collect(this, conditionalDependencies);

            // collect any fixed inputs first
            for (int i = 0; i < node.InputBufferCount; i++)
            {
                if (node.IsInputBufferConditional(i) && !conditionalDependencies[i])
                    continue;

                var source = node.GetInputBufferSource(i);

                if (source == null)
                    continue;

                var sourceNode = source.OwnerNode as TNode;

                if (sourceNode == null)
                    throw new ArgumentException($"Output's owner node isn't node of type {typeof(TNode)}");

                AddSequence(Collect(sourceNode), source, i);
            }

            // this node is start of a sequence with no dependencies. Create new sequence and register it as root one
            if (lastSequence == null)
            {
                createdNewSequence = true;

                lastSequence = new TSequence();
                rootSequences.Add(lastSequence);
            }

            if (createdNewSequence)
                lastSequence.AddStep(node);
            else
            {
                var outputIndex = lastSequenceOutput.FindLinearOutputIndex();
                lastSequence.AddStep(node, lastSequenceInputIndex, outputIndex);
            }

            nodes.Add(node, lastSequence);

            return lastSequence;
        }

        public async Task Execute(TContext context)
        {
            // setup tracking for finished results
            remainingOutputs = outputCount;
            completion = new TaskCompletionSource<bool>();

            // inject own result handler
            resultHandler = context.ResultHandler;
            context.ResultHandler = HandleResult;

            try
            {
                // run the actual sequence
                foreach (var sequence in rootSequences)
                    sequence.ScheduleRun(context.CloneContext());

                // wait for completion
                await completion.Task.ConfigureAwait(false);
            }
            finally
            {
                // restore original result handler
                context.ResultHandler = resultHandler;
            }
        }

        void HandleResult(int index, TBuffer buffer)
        {
            try
            {
                resultHandler?.Invoke(index, buffer);
            }
            finally
            {
                if (Interlocked.Decrement(ref remainingOutputs) == 0)
                    completion.SetResult(true);
            }
        }
    }

    public static class DSP_BuildContextHelper
    {
        public static void Collect<T>(this ValueInput<T> input, Span<bool> mask) where T : unmanaged => throw new NotImplementedException();
        public static void Collect<T>(this ObjectInput<T> input, Span<bool> mask) => throw new NotImplementedException();

        public static void Collect<T>(this int input, Span<bool> mask)
        {
            mask[input] = true;
        }
    }
}
