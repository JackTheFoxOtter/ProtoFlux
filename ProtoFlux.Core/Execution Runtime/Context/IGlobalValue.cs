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
    public interface IGlobalValue
    {
        bool IsWriteable { get; }
        Type ValueType { get; }
        object BoxedValue { get; }
    }

    public interface IGlobalValue<T> : IGlobalValue
    {
        T Value { get; }
        bool SetValue(T newValue);
    }
}
