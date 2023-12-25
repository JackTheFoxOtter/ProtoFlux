using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Runtimes.Execution;

namespace ProtoFlux.Core.TestNodes
{
    public class TestDynamicChangeListener : VoidNode<ExecutionContext>
    {
        public ValueArgument<int> A;
        public ValueArgument<int> B;

        public bool AListensToChanges { get; set; }
        public bool BListensToChanges { get; set; }

        public readonly ValueOutput<int> Output;
    }
}
