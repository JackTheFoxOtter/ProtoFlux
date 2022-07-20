using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace Spaghett.Core
{
    public class ImpulseListMetadata : IElementMetadata
    {
        public int Index { get; internal set; }
        public string Name { get; internal set; }
        public bool IsImplicit { get; internal set; }
        public FieldInfo Field { get; internal set; }

        public ImpulseListMetadata(int index, FieldInfo field)
        {
            Index = index;
            Name = field.Name;
            Field = field;
            IsImplicit = field.GetCustomAttribute<ImplicitImpulseAttribute>() != null;
        }
    }
}
