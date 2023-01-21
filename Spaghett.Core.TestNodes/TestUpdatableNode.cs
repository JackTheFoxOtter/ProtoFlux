using Spaghett.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core.TestNodes
{
    public interface ITestAssignableNode : INode
    {
        void SetValue(int value);
    }

    public class TestAssignableNode : ValueFunctionNode<ExecutionContext, int>, ITestAssignableNode
    {
        public int Value { get; private set; }

        public void SetValue(int value) => Value = value;

        protected override int Compute(ExecutionContext context) => Value;
    }
}
