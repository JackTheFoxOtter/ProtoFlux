using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class OldNodeNameAttribute : Attribute
    {
        public string OldName { get; private set; }

        public OldNodeNameAttribute(string oldName)
        {
            OldName = oldName;
        }
    }
}
