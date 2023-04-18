using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class NodeOverloadAttribute : Attribute
    {
        public string OverloadName { get; private set; }

        public NodeOverloadAttribute(string overloadName)
        {
            this.OverloadName = overloadName;
        }
    }
}
