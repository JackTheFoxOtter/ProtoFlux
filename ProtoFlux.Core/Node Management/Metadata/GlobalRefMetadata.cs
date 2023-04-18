using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public class GlobalRefMetadata : IElementMetadata
    {
        public int Index { get; internal set; }
        public string Name { get; internal set; }
        public Type ValueType { get; internal set; }
        public FieldInfo Field { get; internal set; }

        public GlobalRefMetadata(int index, FieldInfo field)
        {
            this.Index = index;
            this.Name = field.Name;
            this.Field = field;

            ValueType = field.FieldType.GetGenericArguments()[0];
        }
    }
}
