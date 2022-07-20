using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public struct Reference<T>
        where T : INode
    {
        public T Target;
    }
}
