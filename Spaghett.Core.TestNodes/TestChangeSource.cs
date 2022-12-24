using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Runtimes.Execution;

namespace Spaghett.Core.TestNodes
{
    public class TestChangeSource : VoidNode<ExecutionContext>
    {
        public string Name;

        [ChangeSource]
        public readonly ValueOutput<int> Output;

        public override string ToString() => $"Change Source \"{Name}\"";
    }
}
