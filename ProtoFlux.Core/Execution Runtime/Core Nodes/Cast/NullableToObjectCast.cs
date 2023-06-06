using ProtoFlux.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution.Nodes.Casts
{
    [NodeCategory("Casts")]
    [NodeOverload("Core.ValueCast")]
    public class NullableToObjectCast<I> : ObjectFunctionNode<ExecutionContext, object>, ICast
        where I : unmanaged
    {
        public ObjectArgument<I?> Input;

        public bool IsImplicit => true;
        public Type InputType => typeof(I?);

        protected override object Compute(ExecutionContext context) => Input.ReadObject(context);
    }
}
