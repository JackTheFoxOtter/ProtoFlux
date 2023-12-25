using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace ProtoFlux.Core
{
    public abstract class InputMetadataBase : IElementMetadata
    {
        public int Index { get; internal set; }
        public string Name { get; internal set; }
        public FieldInfo Field { get; internal set; }
        public object DefaultValue { get; internal set; }
        public bool IsConditional { get; internal set; }
        public bool? IsListeningToChanges { get; internal set; }
        public PropertyInfo IsListeningToChangesEval { get; internal set; }
        public CrossRuntimeInputAttribute CrossRuntime { get; internal set; }

        public bool IsPotentiallyListeningToChanges => IsListeningToChanges == true || IsListeningToChangesEval != null;

        public InputMetadataBase(int index, FieldInfo field, object defaultValue)
        {
            Index = index;
            Name = field.Name;
            Field = field;
            IsConditional = !field.FieldType.Name.Contains("Argument");
            CrossRuntime = field.GetCustomAttribute<CrossRuntimeInputAttribute>(true);
            DefaultValue = defaultValue;

            IsListeningToChangesEval = field.DeclaringType.GetProperty(field.Name + "ListensToChanges",
                BindingFlags.Public | BindingFlags.Instance);

            if(IsListeningToChangesEval == null)
                IsListeningToChanges = field.GetCustomAttribute<ChangeListenerAttribute>() != null;
        }
    }
}
