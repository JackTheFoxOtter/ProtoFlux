using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public struct ObjectArgument<T> : IInput<T>
    {
        public IOutput<T> Source { get; set; }

        public Type InputType => typeof(T);

        IOutput IInput.Source => Source;
    }

    public struct ObjectInput<T> : IInput<T>
    {
        public IOutput<T> Source { get; set; }

        public Type InputType => typeof(T);

        IOutput IInput.Source => Source;
    }
}
