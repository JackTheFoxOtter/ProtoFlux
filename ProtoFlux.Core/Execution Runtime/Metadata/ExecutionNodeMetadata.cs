using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution
{
    public class ExecutionNodeMetadata
    {
        public int FixedInputCount => FixedInputs.Count;
        public int FixedOutputCount => FixedOutputs.Count;
        public int FixedActionCount => FixedOperations.Count;
        public int FixedLocalsCount => FixedLocals.Count;
        public int FixedStoresCount => FixedStores.Count;
        public int DynamicActionCount => DynamicOperations.Count;

        public int FixedValueStackSize { get; internal set; }
        public int FixedObjectStackSize { get; internal set; }
        public int FixedValueLocalsSize { get; internal set; }
        public int FixedObjectLocalsSize { get; internal set; }
        public int FixedValueStoresSize { get; internal set; }
        public int FixedObjectStoresSize { get; internal set; }

        public short[] DefaultFixedStackLayout { get; private set; }

        public List<InputExecutionMetadata> FixedInputs { get; private set; } = new List<InputExecutionMetadata>();
        public List<OutputExecutionMetadata> FixedOutputs { get; private set; } = new List<OutputExecutionMetadata>();
        public List<OperationExecutionMetadata> FixedOperations { get; private set; } = new List<OperationExecutionMetadata>();
        public List<LocalExecutionMetadata> FixedLocals { get; private set; } = new List<LocalExecutionMetadata>();
        public List<StoreExecutionMetadata> FixedStores { get; private set; } = new List<StoreExecutionMetadata>();
        public List<GlobalRefExecutionMetadata> FixedGlobalRefs { get; private set; } = new List<GlobalRefExecutionMetadata>();
        public List<OperationListExecutionMetadata> DynamicOperations { get; private set; } = new List<OperationListExecutionMetadata>();
        public List<GlobalRefListExecutionMetadata> DynamicGlobalRefs { get; private set; } = new List<GlobalRefListExecutionMetadata>();

        internal void GenerateDefaultStackLayout()
        {
            if (FixedInputs.Count > 0)
            {
                DefaultFixedStackLayout = new short[FixedInputs.Count];
                
                for(int i = 0; i < FixedInputs.Count; i++)
                    DefaultFixedStackLayout[i] = FixedInputs[i].stackOffset;
            }
        }
    }
}
