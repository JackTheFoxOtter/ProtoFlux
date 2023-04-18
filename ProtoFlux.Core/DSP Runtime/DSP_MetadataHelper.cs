using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using ProtoFlux.Core;
using ProtoFlux.Runtimes.Execution;

namespace ProtoFlux.Runtimes.DSP
{
    public static class DSP_MetadataHelper
    {
        static ConcurrentDictionary<Type, DSP_NodeMetadata> _metadataCache = new ConcurrentDictionary<Type, DSP_NodeMetadata>();

        public static DSP_NodeMetadata GetMetadata(Type type)
        {
            if (_metadataCache.TryGetValue(type, out var metadata))
                return metadata;

            var baseMetadata = NodeMetadataHelper.GetMetadata(type);

            metadata = new DSP_NodeMetadata();

            metadata.HasExecutionEntryPoints = baseMetadata.FixedInputs.Any(i => i.CrossRuntime is ExecutionInputAttribute)
                || baseMetadata.DynamicInputs.Any(i => i.CrossRuntime is ExecutionInputAttribute);

            metadata.FixedBufferInputs.AddRange(baseMetadata.FixedInputs.Where(i => IsDSP(i)));
            metadata.FixedBufferOutputs.AddRange(baseMetadata.FixedOutputs.Where(i => IsDSP(i)));
            metadata.DynamicBufferInputs.AddRange(baseMetadata.DynamicInputs.Where(i => IsDSP(i)));
            metadata.DynamicBufferOutputs.AddRange(baseMetadata.DynamicOutputs.Where(i => IsDSP(i)));

            _metadataCache.TryAdd(type, metadata);

            return metadata;

        }

        public static bool IsDSP(InputMetadataBase input)
        {
            if (input.CrossRuntime != null)
                return false;

            return true;
        }

        public static bool IsDSP(OutputMetadataBase output) => true;
    }
}
