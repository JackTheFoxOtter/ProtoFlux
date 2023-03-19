using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Runtimes.Execution;

namespace Spaghett.Core.TestNodes
{
    public class TestChangeListener : VoidNode<ExecutionContext>
    {
        [ChangeListener]
        public ValueArgument<int> A;
        [ChangeListener]
        public ValueArgument<int> B;

        public readonly ValueOutput<int> Output;
    }
}
