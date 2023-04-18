using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public struct AsyncCall : IAsyncCall
    {
        public IOperation Target { get; set; }
        public ImpulseType ImpulseType => ImpulseType.AsyncCall;

        IOperation IImpulse.Target
        {
            get => Target;
            set => Target = value;
        }
    }
}
