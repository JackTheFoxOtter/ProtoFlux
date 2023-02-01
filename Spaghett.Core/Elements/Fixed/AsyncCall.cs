using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public struct AsyncCall : IAsyncCall
    {
        public IAsyncOperation Target { get; set; }
        public ImpulseType ImpulseType => ImpulseType.AsyncCall;

        IOperation IImpulse.Target
        {
            get => Target;
            set => Target = (IAsyncOperation)value;
        }
    }
}
