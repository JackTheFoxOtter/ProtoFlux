using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution.Nodes
{
    [NodeCategory("Core")]
    [NodeOverload("Core.Unbox")]
    public class Unbox<T> : ValueFunctionNode<ExecutionContext, T>
        where T : unmanaged
    {
        public ObjectArgument<object> Input;

        protected override T Compute(ExecutionContext context)
        {
            if (Input.ReadObject(context) is T value)
                return value;

            return default;
        }
    }
}
