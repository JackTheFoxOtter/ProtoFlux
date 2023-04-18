using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution
{
    public readonly struct LocalExecutionMetadata
    {
        public readonly FieldInfo field;
        public readonly Type type;
        public readonly DataClass dataClass;
        public readonly short valueSize;

        public LocalExecutionMetadata(FieldInfo field, DataClass dataClass)
        {
            this.field = field;
            this.type = field.FieldType.GetGenericArguments()[0];
            this.dataClass = dataClass;

            if (dataClass == DataClass.Value)
                valueSize = (short)ExecutionHelper.SizeOf(type);
            else
                valueSize = -1;
        }
    }
}
