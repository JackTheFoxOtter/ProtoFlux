using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public class GlobalRefListMetadata : IElementMetadata
    {
        public int Index { get; internal set; }
        public string Name { get; internal set; }
        public FieldInfo Field { get; internal set; }

        public GlobalRefListMetadata(int index, FieldInfo field)
        {
            this.Index = index;
            this.Name = field.Name;
            this.Field = field;
        }
    }
}
