using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace ProtoFlux.Core
{
    public class InputListMetadata : InputMetadataBase
    {
        public Type TypeConstraint { get; internal set; }
        public DataClass? DataClassConstraint { get; internal set; }

        public InputListMetadata(int index, FieldInfo field, object defaultValue) : base(index, field, defaultValue)
        {
            if(field.FieldType.IsGenericType)
            {
                TypeConstraint = field.FieldType.GetGenericArguments()[0];

                var genericDefinition = field.FieldType.GetGenericTypeDefinition();

                if (genericDefinition == typeof(ValueInputList<>) || genericDefinition == typeof(ValueArgumentList<>))
                    DataClassConstraint = DataClass.Value;
                else if (genericDefinition == typeof(ObjectInputList<>) || genericDefinition == typeof(ObjectArgumentList<>))
                    DataClassConstraint = DataClass.Object;
                else
                    throw new NotImplementedException("Unsupported list type: " + genericDefinition);
            }
        }
    }
}
