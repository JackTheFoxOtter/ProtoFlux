using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution
{
    internal class PushObject<C, T> : ExecutionControlNode<C>
        where C : ExecutionContext
    {
        public T Object;

        public override void Evaluate(C context)
        {
            context.Objects.Push(Object);
        }

        public PushObject(T @object)
        {
            this.Object = @object;
        }
    }
}
