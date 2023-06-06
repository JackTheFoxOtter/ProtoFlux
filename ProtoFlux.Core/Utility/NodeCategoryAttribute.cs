using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class NodeCategoryAttribute : Attribute
    {
        public string Name { get; private set; }

        public NodeCategoryAttribute(string name)
        {
            Name = name;
        }
    }
}
