using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Runtimes.Execution;

namespace ProtoFlux.Core.TestNodes
{
    public class TestContinuousChange : VoidNode<ExecutionContext>
    {
        [ContinuouslyChanging]
        public readonly ValueOutput<int> Output;
    }
}
