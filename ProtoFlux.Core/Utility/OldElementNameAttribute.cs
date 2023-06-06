using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
    public class OldElementNameAttribute : Attribute
    {
        public string OldName { get; private set; }

        public OldElementNameAttribute(string oldName)
        {
            OldName = oldName;
        }
    }
}
