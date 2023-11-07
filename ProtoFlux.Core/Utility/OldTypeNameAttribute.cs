using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class OldTypeNameAttribute : Attribute
    {
        public string OldName { get; private set; }

        public OldTypeNameAttribute(string oldName)
        {
            OldName = oldName;
        }
    }
}
