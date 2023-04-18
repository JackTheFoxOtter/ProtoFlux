using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public interface IInput
    {
        Type InputType { get; }
        IOutput Source { get; }
    }

    public interface IInput<T> : IInput
    {
        new IOutput<T> Source { get; set; }
    }

    public interface IValueInput<T> : IInput<T>
        where T : unmanaged
    {
        new IValueOutput<T> Source { get; set; }
    }

    public interface IObjectInput<T> : IInput<T>
    {
        new IObjectOutput<T> Source { get; set; }
    }
}
