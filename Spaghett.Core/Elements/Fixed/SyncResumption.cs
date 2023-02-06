using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public struct SyncResumption : ISyncResumption
    {
        public ISyncOperation Target { get; set; }
        public ImpulseType ImpulseType => ImpulseType.SyncResumption;

        IOperation IImpulse.Target { get => Target; set => Target = (ISyncOperation)value; }
    }
}
