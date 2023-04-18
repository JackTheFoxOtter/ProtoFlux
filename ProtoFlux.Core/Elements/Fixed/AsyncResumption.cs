using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public struct AsyncResumption : IAsyncResumption
    {
        public IOperation Target { get; set; }
        public ImpulseType ImpulseType => ImpulseType.AsyncResumption;
    }
}
