using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Runtimes.Execution
{
    internal class LoadValueFromLocal<C> : ExecutionControlNode<C>
        where C : ExecutionContext
    {
        public int Size;
        public int Offset;

        public override void Evaluate(C context)
        {
            Console.WriteLine("PushValueFromLocal");
            context.Values.Load(Size, Offset);
        }

        public LoadValueFromLocal(int size, int offset)
        {
            this.Size = size;
            this.Offset = offset;
        }
    }

    internal class LoadObjectFromLocal<C> : ExecutionControlNode<C>
    where C : ExecutionContext
    {
        public int Size;
        public int Offset;

        public override void Evaluate(C context)
        {
            Console.WriteLine("PushObjectFromLocal");
            context.Objects.Load(Size, Offset);
        }

        public LoadObjectFromLocal(int size, int offset)
        {
            this.Size = size;
            this.Offset = offset;
        }
    }
}
