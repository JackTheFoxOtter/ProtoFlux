using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.DSP
{
    readonly struct DSP_Dependency<TSequence>
        where TSequence : class
    {
        public readonly TSequence sequence;
        public readonly int inputIndex;
        public readonly int outputIndex;

        // Indicates that result isn't passed to another sequence, but provided to the computation result
        public bool IsResultDependency => sequence == null;

        public DSP_Dependency(TSequence sequence, int inputIndex, int outputIndex)
        {
            this.sequence = sequence;
            this.inputIndex = inputIndex;
            this.outputIndex = outputIndex;
        }
    }
}
