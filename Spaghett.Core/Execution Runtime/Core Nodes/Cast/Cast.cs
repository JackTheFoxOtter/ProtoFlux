using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    public abstract class ValueCast<I,O> : ValueFunctionNode<ExecutionContext, O>
        where I : unmanaged
        where O : unmanaged
    {
        public ValueInput<I> Input;
        public override bool IsPassthrough => true;
    }

    [ObjectCast]
    [NodeOverload("Core.ObjectCast")]
    public class ObjectCast<I, O> : ObjectFunctionNode<ExecutionContext, O>
        where I : class
        where O : class
    {
        public ObjectInput<I> Input;

        public override bool IsPassthrough => base.IsPassthrough;

        protected override O Compute(ExecutionContext context) => Input.ReadObject(context) as O;
    }
}
