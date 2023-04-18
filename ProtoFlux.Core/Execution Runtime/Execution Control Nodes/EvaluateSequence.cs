using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution
{
    internal class EvaluateSequence<C> : ExecutionControlNode<C>
        where C : ExecutionContext
    {
        public EvaluationSequence<C> Sequence;

        public override void Evaluate(C context) => Sequence.Evaluate(context);

        public EvaluateSequence(EvaluationSequence<C> sequence)
        {
            this.Sequence = sequence;
        }
    }
}
