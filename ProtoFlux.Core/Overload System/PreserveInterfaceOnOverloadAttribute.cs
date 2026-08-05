using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    /// <summary>
    /// Indicates that when overloading, the interface should be preserved, even if a more direct type could be matched
    /// </summary>
    [AttributeUsage(AttributeTargets.Interface, AllowMultiple = false)]
    public class PreserveInterfaceOnOverloadAttribute : Attribute
    {
    }
}
