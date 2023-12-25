using ProtoFlux.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core.TestNodes
{
    public class TestDynamicChangeSource : VoidNode<ExecutionContext>
    {
        public string Name;

        public readonly ValueOutput<int> Output;

        public OutputChangeSource OutputChangeType { get; set; }

        public override string ToString() => $"Dynamic Change Source \"{Name}\"";
    }
}
