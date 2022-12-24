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
        public ValueInput<int> A;
        [ChangeListener]
        public ValueInput<int> B;

        public readonly ValueOutput<int> Output;
    }
}
