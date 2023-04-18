using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace ProtoFlux.Core
{
    public class ReferenceMetadata : IElementMetadata
    {
        public int Index { get; internal set; }
        public string Name { get; internal set; }
        public Type ReferenceType { get; internal set; }
        public FieldInfo Field { get; internal set; }

        public ReferenceMetadata(int index, FieldInfo field)
        {
            Index = index;
            Name = field.Name;
            Field = field;
            ReferenceType = field.FieldType.GetGenericArguments()[0];
        }
    }
}
