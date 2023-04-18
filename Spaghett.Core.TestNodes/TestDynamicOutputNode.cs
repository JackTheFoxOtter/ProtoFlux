using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Runtimes.Execution;
using ExecutionContext = ProtoFlux.Runtimes.Execution.ExecutionContext;

namespace ProtoFlux.Core.TestNodes
{
    public class TestDynamicOutputNode : VoidNode<ExecutionContext>
    {
        public const float OUTPUT_FACTOR = 0.1f;

        public readonly OutputList OutputList;

        protected override void ComputeOutputs(ExecutionContext context)
        {
            for (int i = 0; i < OutputList.Count; i++)
                OutputList.GetValueOutput<float>(i).Write(OUTPUT_FACTOR * i, context);
        }
    }
}
