using ProtoFlux.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core.TestNodes
{
    public class TestPossibleContiuationsFlow : VoidNode<ExecutionContext>
    {
        [PossibleContinuations(nameof(OnFirst))]
        public readonly Operation First;

        [PossibleContinuations(nameof(OnSecond))]
        public readonly Operation Second;

        public Continuation OnFirst;
        public Continuation OnSecond;

        IOperation DoFirst(ExecutionContext context) => OnFirst.Target;
        IOperation DoSecond(ExecutionContext context) => OnSecond.Target;
    }
}
