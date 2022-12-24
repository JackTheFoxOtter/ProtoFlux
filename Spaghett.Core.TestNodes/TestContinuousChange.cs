using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Runtimes.Execution;

namespace Spaghett.Core.TestNodes
{
    public class TestContinuousChange : VoidNode<ExecutionContext>
    {
        [ContinouslyChanging]
        public readonly ValueOutput<int> Output;
    }
}
