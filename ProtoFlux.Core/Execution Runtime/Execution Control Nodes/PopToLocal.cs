using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution
{
    internal class PopToLocal<C> : ExecutionControlNode<C>
        where C : ExecutionContext
    {
        public readonly LocalNodeData Mapping;

        public override void Evaluate(C context)
        {
            context.PopToLocal(Mapping);
        }

        public PopToLocal(in LocalNodeData mapping)
        {
            this.Mapping = mapping;
        }
    }
}
