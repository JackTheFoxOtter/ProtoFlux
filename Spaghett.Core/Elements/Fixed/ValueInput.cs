using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public struct ValueArgument<T> : IValueInput<T>
        where T : unmanaged
    {
        public IValueOutput<T> Source { get; set; }

        public Type InputType => typeof(T);

        IOutput IInput.Source => Source;

        IOutput<T> IInput<T>.Source { get => Source; set => Source = (IValueOutput<T>)value; }
    }

    public struct ValueInput<T> : IValueInput<T>
        where T : unmanaged
    {
        public IValueOutput<T> Source { get; set; }

        public Type InputType => typeof(T);

        IOutput IInput.Source => Source;

        IOutput<T> IInput<T>.Source { get => Source; set => Source = (IValueOutput<T>)value; }
    }
}
