using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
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
}
