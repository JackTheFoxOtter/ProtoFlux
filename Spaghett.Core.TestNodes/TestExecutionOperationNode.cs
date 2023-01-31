using Spaghett.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core.TestNodes
{
    public interface ITestExecutionOperation : INode
    {
        void Run(ExecutionContext context, int value);
    }

    public class TestExecutionOperationNode : VoidNode<ExecutionContext>, ITestExecutionOperation
    {
        public override bool CanBeEvaluated => false;

        public readonly ValueOutput<int> Value;
        public Continuation Pulse;

        public void Run(ExecutionContext context, int value)
        {
            Value.Write(value, context);
            Pulse.Execute(context);
        }
    }
}
