using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Reflection;
using ProtoFlux.Core;
using System.Xml.Linq;

namespace ProtoFlux.Runtimes.Execution
{
    public class SimpleGlobalValue<T> : IGlobalValue<T>
    {
        public T Value { get; private set; }
        public object BoxedValue => Value;
        public bool IsWriteable => true;
        public Type ValueType => typeof(T);
        public bool SetValue(T newValue)
        {
            Value = newValue;
            return true;
        }
    }
}
