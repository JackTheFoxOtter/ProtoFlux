using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace ProtoFlux.Core
{
    public class ImpulseListMetadata : IElementMetadata
    {
        public int Index { get; internal set; }
        public string Name { get; internal set; }
        public ImpulseType? Type { get; internal set; }
        public FieldInfo Field { get; internal set; }

        public ImpulseListMetadata(int index, FieldInfo field)
        {
            Index = index;
            Name = field.Name;
            Field = field;

            if (field.FieldType == typeof(ContinuationList))
                Type = ImpulseType.Continuation;
            else if (field.FieldType == typeof(CallList))
                Type = ImpulseType.Call;
            else if (field.FieldType == typeof(AsyncCallList))
                Type = ImpulseType.AsyncCall;
        }
    }
}
