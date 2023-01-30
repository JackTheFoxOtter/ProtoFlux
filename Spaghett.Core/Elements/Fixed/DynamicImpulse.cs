using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public struct Impulse : IImpulse
    {
        public IOperation Target { get; set; }
    }
}
