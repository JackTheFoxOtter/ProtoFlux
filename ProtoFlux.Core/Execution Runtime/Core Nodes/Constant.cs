using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution.Nodes
{
    [NodeOverload("Core.Constant")]
    public class ValueConstant<T> : ValueFunctionNode<ExecutionContext, T>
        where T : unmanaged
    {
        public T Value;

        protected override T Compute(ExecutionContext context) => Value;
    }

    [NodeOverload("Core.Constant")]
    public class ObjectConstant<T> : ObjectFunctionNode<ExecutionContext, T>
    {
        public T Value;

        protected override T Compute(ExecutionContext context) => Value;
    }

    public static class ConstantHelper
    {
        public static ValueConstant<T> AddValueConstant<T>(this ExecutionRuntime<ExecutionContext> runtime, T value)
            where T : unmanaged
        {
            var constant = runtime.AddNode<ValueConstant<T>>();

            constant.Value = value;

            return constant;
        }

        public static ObjectConstant<T> AddObjectConstant<T>(this ExecutionRuntime<ExecutionContext> runtime, T value)
        {
            var constant = runtime.AddNode<ObjectConstant<T>>();

            constant.Value = value;

            return constant;
        }
    }
}
