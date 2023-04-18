using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.DSP
{
    public abstract class DSP_Buffer
    {
        public abstract Type BufferType { get; }
        public abstract void Recycle();
    }
}
