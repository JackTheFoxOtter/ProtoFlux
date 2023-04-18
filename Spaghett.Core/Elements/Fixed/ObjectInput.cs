using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public struct ObjectArgument<T> : IObjectInput<T>
    {
        public IObjectOutput<T> Source { get; set; }

        public Type InputType => typeof(T);

        IOutput IInput.Source => Source;
        IOutput<T> IInput<T>.Source { get => Source; set => Source = (IObjectOutput<T>)value; }
    }

    public struct ObjectInput<T> : IObjectInput<T>
    {
        public IObjectOutput<T> Source { get; set; }

        public Type InputType => typeof(T);

        IOutput IInput.Source => Source;
        IOutput<T> IInput<T>.Source { get => Source; set => Source = (IObjectOutput<T>)value; }
    }
}
