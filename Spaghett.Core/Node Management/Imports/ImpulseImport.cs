using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public struct ImpulseImport
    {
        public readonly IOperation target;
        public readonly bool isAsync;

        public ImpulseImport(IOperation target, bool isAsync)
        {
            this.target = target;
            this.isAsync = isAsync;
        }
    }
}
