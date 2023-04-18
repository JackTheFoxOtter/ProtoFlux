using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public class ValueOutput<T> : Output<T>, IValueOutput<T>
        where T : unmanaged
    {
        public override DataClass OutputDataClass => DataClass.Value;

        public ValueOutput(Node owner) : base(owner)
        {
        }
    }
}
