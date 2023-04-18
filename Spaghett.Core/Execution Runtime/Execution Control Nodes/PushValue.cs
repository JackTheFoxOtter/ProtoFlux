using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution
{
    internal class PushValue<C, T> : ExecutionControlNode<C>
        where T : unmanaged
        where C : ExecutionContext
    {
        public T Value;

        public override void Evaluate(C context)
        {
            context.Values.Push(Value);
        }

        public PushValue(T value)
        {
            this.Value = value;
        }
    }
}
