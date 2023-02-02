using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace Spaghett.Core
{
    public class OperationListMetadata : IElementMetadata
    {
        public int Index { get; internal set; }
        public string Name { get; internal set; }
        public FieldInfo Field { get; internal set; }

        public OperationListMetadata(int index, FieldInfo field)
        {
            Index = index;
            Name = field.Name;
            Field = field;
        }
    }
}
