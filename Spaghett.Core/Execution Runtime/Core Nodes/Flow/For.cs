using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    public class For : ActionNode<ExecutionContext>
    {
        public override bool CanBeEvaluated => false;

        public ValueInput<int> Count;
        public ValueInput<bool> Reverse;

        public Impulse LoopStart;
        public Impulse LoopIteration;
        public Impulse LoopEnd;

        public readonly ValueOutput<int> Iteration;

        public override void Run(ExecutionContext context)
        {
            var _count = Count.Evaluate(context);
            var _reverse = Reverse.Evaluate(context);

            LoopStart.Execute(context);

            if(_reverse)
            {
                for(int i = _count - 1; i >= 0; i--)
                {
                    Iteration.Write(i, context);
                    LoopIteration.Execute(context);
                }
            }
            else
            {
                for(int i = 0; i < _count; i++)
                {
                    Iteration.Write(i, context);
                    LoopIteration.Execute(context);
                }
            }

            context.ContinueWith(LoopEnd);
        }
    }
}
