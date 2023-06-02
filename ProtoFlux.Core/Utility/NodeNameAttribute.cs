using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class NodeNameAttribute : Attribute
    {
        public string Name { get; private set; }
        public bool SimpleView { get; private set; }

        public NodeNameAttribute(string name, bool simpleView = false)
        {
            Name = name;
            SimpleView = simpleView;
        }
    }
}
