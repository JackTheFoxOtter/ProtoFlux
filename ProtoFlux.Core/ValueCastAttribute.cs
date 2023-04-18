using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public class ValueCastAttribute : Attribute
    {
        public Type From { get; private set; }
        public Type To { get; private set; }

        public ValueCastAttribute(Type from, Type to)
        {
            From = from;
            To = to;
        }
    }
}
