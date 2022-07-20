using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace Spaghett.Core
{
    public class InputMetadata : InputMetadataBase
    {
        public DataClass DataClass { get; internal set; }
        public Type InputType { get; internal set; }
        public object DefaultValue { get; internal set; }        

        public InputMetadata(int index, FieldInfo field, DataClass dataClass, object defaultValue)
            : base(index, field)
        {
            DataClass = dataClass;
            InputType = field.FieldType.GenericTypeArguments[0];
            DefaultValue = defaultValue;
        }
    }
}
