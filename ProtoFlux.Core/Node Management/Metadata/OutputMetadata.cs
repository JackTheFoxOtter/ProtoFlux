using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace ProtoFlux.Core
{
    public class OutputMetadata : OutputMetadataBase
    {
        public Type OutputType { get; private set; }
        public DataClass DataClass { get; private set; }
        public bool IsImplicit { get; private set; }

        public OutputMetadata(int index, Type ownerType, Type outputType, DataClass dataClass)
            : base(index, ownerType, null)
        {
            OutputType = outputType;
            DataClass = dataClass;
            IsImplicit = true;
        }

        public OutputMetadata(int index, FieldInfo field, DataClass dataClass)
            : base(index, field.DeclaringType, field)
        {
            OutputType = field.FieldType.GenericTypeArguments[0];
            DataClass = dataClass;
            IsImplicit = false;
        }
    }
}
