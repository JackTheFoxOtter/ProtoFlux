using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public struct ValueArgument<T> : IInput<T>
        where T : unmanaged
    {
        public IOutput<T> Source { get; set; }

        public Type InputType => typeof(T);

        IOutput IInput.Source => Source;
    }

    public struct ValueInput<T> : IInput<T>
        where T : unmanaged
    {
        public IOutput<T> Source { get; set; }

        public Type InputType => typeof(T);

        IOutput IInput.Source => Source;
    }
}
