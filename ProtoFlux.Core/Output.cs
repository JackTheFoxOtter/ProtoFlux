using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public abstract class Output<T> : IOutput<T>
    {
        public Node OwnerNode => _node;

        public Type OutputType => typeof(T);

        public abstract DataClass OutputDataClass { get; }

        public Output(Node owner)
        {
            _node = owner;
        }

        Node _node;

        public override string ToString()
        {
            if (OwnerNode is DataImportNode)
                return $"Data Import ({typeof(T)}) on {OwnerNode?.Runtime?.Group?.Name}";
            else
                return $"Output<{typeof(T)}> ({OwnerNode.GetOutputName(this.FindLinearOutputIndex())} on {OwnerNode})";
        }
    }
}
