using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public class ObjectOutput<T> : Output<T>, IObjectOutput<T>
    {
        public override DataClass OutputDataClass => DataClass.Object;

        public ObjectOutput(Node owner) : base(owner)
        {
        }
    }
}
