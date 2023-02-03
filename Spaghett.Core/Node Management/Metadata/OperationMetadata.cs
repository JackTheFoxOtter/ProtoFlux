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
        public bool IsAsync { get; internal set; }

        public OperationMetadata(int index, bool isAsync)
        {
            Index = index;
            Name = "*";
            IsAsync = isAsync;
        }

        public OperationMetadata(int index, FieldInfo field)
        {
            Index = index;
            Name = field.Name;
            Field = field;

            if (field.FieldType == typeof(AsyncOperation))
                IsAsync = true;
        }
    }
}
