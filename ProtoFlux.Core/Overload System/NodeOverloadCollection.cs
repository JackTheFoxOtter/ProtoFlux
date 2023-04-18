using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public class NodeOverloadCollection
    {
        public int Count => _overloads.Count;

        public IEnumerable<Type> Overloads => _overloads;

        List<Type> _overloads = new List<Type>();

        internal void Add(Type type)
        {
            _overloads.Add(type);
        }

        public override string ToString()
        {
            if (Count == 0)
                return "No overloads";
            else
                return $"{Count} overloads: " + string.Join(", ", _overloads);
        }
    }

}
