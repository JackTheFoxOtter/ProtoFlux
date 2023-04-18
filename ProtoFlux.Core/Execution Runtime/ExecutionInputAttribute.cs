using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution
{
    [AttributeUsage(AttributeTargets.Field)]
    public class ExecutionInputAttribute : CrossRuntimeInputAttribute
    {
        public override bool IsValidTargetRuntime(NodeRuntime runtime)
        {
            var type = runtime.GetType();

            if (!type.IsGenericType)
                return false;

            return type.GetGenericTypeDefinition() == typeof(ExecutionRuntime<>);
        }
    }
}
