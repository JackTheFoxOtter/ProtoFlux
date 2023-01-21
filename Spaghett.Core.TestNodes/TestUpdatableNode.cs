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
        int _value;

        public void SetValue(int value) => _value = value;

        protected override int Compute(ExecutionContext context) => _value;
    }
}
