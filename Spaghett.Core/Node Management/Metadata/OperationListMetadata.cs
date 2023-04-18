using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace ProtoFlux.Core
{
    public class OperationListMetadata : IElementMetadata
    {
        public int Index { get; internal set; }
        public string Name { get; internal set; }
        public FieldInfo Field { get; internal set; }
        public bool SupportsSync { get; internal set; }
        public bool SupportsAsync { get; internal set; }
        public PossibleContinuationsAttribute PossibleContinuations { get; internal set; }

        public OperationListMetadata(int index, FieldInfo field, bool supportsSync, bool supportsAsync)
        {
            Index = index;
            Name = field.Name;
            Field = field;
            SupportsSync = supportsSync;
            SupportsAsync = supportsAsync;
            PossibleContinuations = field.GetCustomAttribute<PossibleContinuationsAttribute>();
        }
    }
}
