using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace ProtoFlux.Core
{
    public class OutputListMetadata : OutputMetadataBase
    {
        public Type TypeConstraint { get; internal set; }
        public DataClass? DataClassConstraint { get; internal set; }


        public OutputListMetadata(int index, FieldInfo field)
            : base(index, field.DeclaringType, field)
        {
            if (field.FieldType.IsGenericType)
            {
                TypeConstraint = field.FieldType.GetGenericArguments()[0];

                var genericDefinition = field.FieldType.GetGenericTypeDefinition();

                if (genericDefinition == typeof(ValueOutputList<>))
                    DataClassConstraint = DataClass.Value;
                else if (genericDefinition == typeof(ObjectOutputList<>))
                    DataClassConstraint = DataClass.Object;
                else
                    throw new NotImplementedException("Unsupported list type: " + genericDefinition);
            }
        }
    }
}
