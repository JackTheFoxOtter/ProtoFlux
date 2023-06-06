using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution.Nodes.Casts
{
    [NodeCategory("Casts")]
    [NodeOverload("Core.ValueCast")]
    public class ValueToObjectCast<I> : ObjectFunctionNode<ExecutionContext, object>, ICast
        where I : unmanaged
    {
        public ValueArgument<I> Input;

        public override bool IsPassthrough => true;

        public bool IsImplicit => true;
        public Type InputType => typeof(I);

        protected override object Compute(ExecutionContext context) => Input.ReadValue(context);
    }
}
