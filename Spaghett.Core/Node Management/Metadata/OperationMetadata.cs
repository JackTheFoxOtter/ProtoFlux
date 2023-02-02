using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace Spaghett.Core
{
    public class OperationMetadata : IElementMetadata
    {
        public int Index { get; internal set; }
        public string Name { get; internal set; }
        public FieldInfo Field { get; internal set; }
        public bool IsSelf => Name == "*";

        public OperationMetadata(int index)
        {
            Index = index;
            Name = "*";
        }

        public OperationMetadata(int index, FieldInfo field)
        {
            Index = index;
            Name = field.Name;
            Field = field;
        }
    }
}
