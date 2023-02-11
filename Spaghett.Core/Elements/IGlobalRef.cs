using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public interface IGlobalRef
    {
        void ClearReference();
    }

    public interface IGlobalRef<T>
    {
        Global<T> Global { get; set; }
    }
}
