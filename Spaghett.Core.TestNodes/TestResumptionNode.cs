using Spaghett.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core.TestNodes
{
    public class TestResumptionNode : VoidNode<ExecutionContext>
    {
        public SyncResumption Next;
    }
}
