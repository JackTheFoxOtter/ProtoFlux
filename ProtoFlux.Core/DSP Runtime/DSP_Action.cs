using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.DSP
{
    public abstract class DSP_Action<TNode, TSequence, TContext, TBuffer, TAction>
        where TNode : class, IDSP_Node<TBuffer, TContext>
        where TSequence : DSP_Sequence<TNode, TSequence, TContext, TBuffer, TAction>
        where TContext : DSP_Context<TBuffer, TContext>
        where TBuffer : DSP_Buffer
        where TAction : DSP_Action<TNode, TSequence, TContext, TBuffer, TAction>
    {
        public  TNode Node { get; private set; }
        // Input index that the previous output buffer maps to
        public int InputIndex { get; private set; } = -1;
        // Output index of the previous step that it consumes
        public int OutputIndex { get; private set; } = -1;

        List<DSP_Dependency<TSequence>> _dependencies;

        public DSP_Action(TNode node)
        {
            this.Node = node;
        }

        public void MapInputOutput(int inputIndex, int outputIndex)
        {
            InputIndex = inputIndex;
            OutputIndex = outputIndex;
        }

        public void Execute(TContext context, TAction next)
        {
            // provide dependencies
            Node.Process(context);

            TSequence continuation = null;

            if (_dependencies != null)
            {
                for(int i = 0; i < _dependencies.Count; i++)
                {
                    var dependency = _dependencies[i];
                    var sourceBuffer = context.GetOutputBuffer(dependency.outputIndex);

                    bool canPassBuffer = true;

                    // check if there is anything that will consume this output buffer
                    if (next != null && next.OutputIndex == dependency.outputIndex)
                        canPassBuffer = false; // it's being used by the next step, must copy buffer
                    else
                    {
                        // check other dependencies to figure out if any of them have this buffer as dependency too
                        // start searching from the next one - if there are multiple dependencies, the last one can
                        // just get the straight buffer, without having to unecessarily copy it
                        for(int j = i+1; j < _dependencies.Count; j++)
                        {
                            if(_dependencies[i].outputIndex == dependency.outputIndex)
                            {
                                canPassBuffer = false;
                                break;
                            }
                        }
                    }

                    if (!canPassBuffer)
                        sourceBuffer = context.CloneBuffer(sourceBuffer);
                    else
                    {
                        // clear the buffer in the context so it cannot be used again and so it doesn't get recycled after
                        context.ClearOutputBuffer(dependency.outputIndex);
                    }

                    // Set the dependency and check if the dependent sequence is ready to run
                    if (dependency.IsResultDependency)
                    {
                        // it's a result dependency
                        context.SetResult(dependency.inputIndex, sourceBuffer);
                    }
                    else if(dependency.sequence.SetDependency(dependency.inputIndex, sourceBuffer))
                    {
                        // if this is last element and there's only a single continuation, we can just run
                        if (continuation != null || next != null)
                            dependency.sequence.ScheduleRun(context.CloneContext());
                        else
                            continuation = dependency.sequence;
                    }
                }
            }

            if (next != null)
                context.RemapBuffersAndRecycle(next.OutputIndex, next.InputIndex);
            else if (continuation != null)
            {
                // recycle any remaining buffers
                context.RecycleBuffers();

                // run the next sequence directly, reusing the same context
                continuation.RunSequence(context);
            }
            else
                context.RecycleContext(); // nothing happens after this one, recycle the whole context
        }

        public void RequestResultDependency(int outputIndex, int resultIndex) => RequestDepedency(null, resultIndex, outputIndex);

        public void RequestDepedency(TSequence sequence, int inputIndex, int outputIndex)
        {
            if (_dependencies == null)
                _dependencies = new List<DSP_Dependency<TSequence>>();

            _dependencies.Add(new DSP_Dependency<TSequence>(sequence, inputIndex, outputIndex));
        }
    }
}
