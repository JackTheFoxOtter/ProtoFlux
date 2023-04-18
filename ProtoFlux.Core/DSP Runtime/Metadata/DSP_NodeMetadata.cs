using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.DSP
{
    public class DSP_NodeMetadata
    {
        public int FixedBufferInputCount => FixedBufferInputs.Count;
        public int FixedBufferOutputCount => FixedBufferOutputs.Count;
        public int DynamicBufferInputCount => DynamicBufferInputs.Count;
        public int DynamicBufferOutputCount => DynamicBufferOutputs.Count;
        public bool HasExecutionEntryPoints { get; internal set; }

        public List<InputMetadata> FixedBufferInputs { get; private set; } = new List<InputMetadata>();
        public List<OutputMetadata> FixedBufferOutputs { get; private set; } = new List<OutputMetadata>();
        public List<InputListMetadata> DynamicBufferInputs { get; private set; } = new List<InputListMetadata>();
        public List<OutputListMetadata> DynamicBufferOutputs { get; private set; } = new List<OutputListMetadata>();
    }
}
