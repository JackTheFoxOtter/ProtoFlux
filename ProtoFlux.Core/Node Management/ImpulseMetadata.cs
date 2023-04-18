using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace ProtoFlux.Core
{
    public class ImpulseMetadata : IElementMetadata
    {
        public int Index { get; internal set; }
        public string Name { get; internal set; }
        public ImpulseType Type { get; internal set; }
        public FieldInfo Field { get; internal set; }

        public ImpulseMetadata(int index, FieldInfo field)
        {
            Index = index;
            Name = field.Name;
            Field = field;

            if (field.FieldType == typeof(Continuation))
                Type = ImpulseType.Continuation;
            else if (field.FieldType == typeof(Call))
                Type = ImpulseType.Call;
            else if (field.FieldType == typeof(AsyncCall))
                Type = ImpulseType.AsyncCall;
            else if (field.FieldType == typeof(SyncResumption))
                Type = ImpulseType.SyncResumption;
            else if (field.FieldType == typeof(AsyncResumption))
                Type = ImpulseType.AsyncResumption;
            else
                throw new NotImplementedException("Unsupported type of call: " + field.FieldType);
        }
    }
}
