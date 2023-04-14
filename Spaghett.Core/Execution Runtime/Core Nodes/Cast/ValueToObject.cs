using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes.Casts
{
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
