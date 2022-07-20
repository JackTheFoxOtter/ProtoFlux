using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public interface IInputList
    {
        int Count { get; }

        IOutput GetInputSource(int index);
        Type GetInputType(int index);

    }
}
