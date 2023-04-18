using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public abstract class OutputNode<T> : Node, IOutput<T>
    {
        public Node OwnerNode => this;
        public int OutputIndex => 0;

        public Type OutputType => typeof(T);

        public abstract  DataClass OutputDataClass { get; }
    }

    public abstract class ValueOutputNode<T> : OutputNode<T>
        where T: unmanaged
    {
        public override DataClass OutputDataClass => DataClass.Value;
    }
}
