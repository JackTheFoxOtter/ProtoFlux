using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution
{
    internal class EvaluationAnalysisContext<C>
        where C : ExecutionContext
    {
        public ExecutionRuntime<C> Runtime { get; private set; }

        HashSet<EvaluationSequence<C>> processedSequences = new HashSet<EvaluationSequence<C>>();
        HashSet<IExecutionNode<C>> globalEvaluatedNodes = new HashSet<IExecutionNode<C>>();
        HashSet<IExecutionNode<C>> sequenceEvaluatedNodes = new HashSet<IExecutionNode<C>>();
        HashSet<IExecutionNode<C>> localNodes = new HashSet<IExecutionNode<C>>();

        public EvaluationAnalysisContext(ExecutionRuntime<C> runtime)
        {
            this.Runtime = runtime;
        }

        public bool BeginSequence(EvaluationSequence<C> sequence)
        {
            if (!processedSequences.Add(sequence))
                return false;

            sequenceEvaluatedNodes.Clear();

            return true;
        }

        public bool MarkNodeEvaluated(IExecutionNode<C> node, EvaluationSequence<C> sequence, bool external)
        {
            if (!external)
            {
                // Multi-evaluated nodes within the same sequence are mostly left for the sequence to handle
                // We don't need to split the sequences, but we still need to track it as multi-evaluated node
                // in order to allocate stack space for it
                if (!sequenceEvaluatedNodes.Add(node))
                {
                    localNodes.Add(node);
                    return true;
                }
            }

            if(!globalEvaluatedNodes.Add(node))
            {
                // another evaluation sequence has already evaluated this node, must split the evaluation at this point
                var splitSequence = Runtime.EnsureSequence(node);

                // since it's evaluted from multiple sources, this sequence must be made static
                splitSequence.MarkLocal();

                // consider it already to be evaluated, since it's just a split of already processed branch of nodes
                processedSequences.Add(splitSequence);

                localNodes.Add(node);
            }

            // Hasn't been evaluated yet
            return false;
        }

        public void MarkLocal(IExecutionNode<C> node) => localNodes.Add(node);

        public IEnumerable<IExecutionNode<C>> LocalNodes => localNodes;
    }
}
