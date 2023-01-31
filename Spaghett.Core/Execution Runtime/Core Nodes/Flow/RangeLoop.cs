using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    [NodeOverload("Core.RangeLoop")]
    public class RangeLoopInt : ActionNode<ExecutionContext>
    {
        public override bool CanBeEvaluated => false;

        public ValueInput<int> Start;
        public ValueInput<int> End;
        [DefaultValue(1)]
        public ValueInput<int> StepSize;

        public Continuation LoopStart;
        public Continuation LoopIteration;
        public Continuation LoopEnd;

        public readonly ValueOutput<int> Current;

        public override void Run(ExecutionContext context)
        {
            var _start = Start.Evaluate(context);
            var _end = End.Evaluate(context);
            var _stepSize = StepSize.Evaluate(context);

            LoopStart.Execute(context);

            if(_stepSize > 0)
            {
                var current = _start;

                if (_start > _end)
                {
                    // reverse direction
                    while(current >= _end)
                    {
                        Current.Write(current, context);
                        LoopIteration.Execute(context);

                        current -= _stepSize;
                    }
                }
                else
                {
                    while(current <= _end)
                    {
                        Current.Write(current, context);
                        LoopIteration.Execute(context);

                        current += _stepSize;
                    }
                }
            }

            context.ContinueWith(LoopEnd);
        }
    }
}
