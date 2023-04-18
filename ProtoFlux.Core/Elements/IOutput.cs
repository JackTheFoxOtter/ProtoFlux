using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public interface IOutput
    {
        Node OwnerNode { get; }
        Type OutputType { get; }
        DataClass OutputDataClass { get; }
    }

    public interface IOutput<T> : IOutput
    {
        
    }

    public interface IObjectOutput<T> : IOutput<T>
    {

    }

    public interface IValueOutput<T> : IOutput<T>
        where T : unmanaged
    { 
    }
}
