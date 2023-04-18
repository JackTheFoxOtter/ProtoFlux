using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public struct Call : ICall
    {
        public ISyncOperation Target { get; set; }
        public ImpulseType ImpulseType => ImpulseType.Call;

        IOperation IImpulse.Target
        {
            get => Target;
            set => Target = (ISyncOperation)value;
        }
    }
}
