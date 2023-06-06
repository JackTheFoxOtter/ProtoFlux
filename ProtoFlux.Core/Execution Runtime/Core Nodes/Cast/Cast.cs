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
    public abstract class ValueCast<I,O> : ValueFunctionNode<ExecutionContext, O>, ICast
        where I : unmanaged
        where O : unmanaged
    {
        public ValueArgument<I> Input;
        public override bool IsPassthrough => true;

        public Type InputType => typeof(I);

        public bool IsImplicit => TypeHelper.CanImplicitlyConvertTo(InputType, OutputType);
    }

    [NodeCategory("Casts")]
    [ObjectCast]
    [NodeOverload("Core.ObjectCast")]
    public class ObjectCast<I, O> : ObjectFunctionNode<ExecutionContext, O>, ICast
        where I : class
        where O : class
    {
        public ObjectArgument<I> Input;

        public override bool IsPassthrough => true;

        protected override O Compute(ExecutionContext context) => Input.ReadObject(context) as O;

        public Type InputType => typeof(I);

        public bool IsImplicit => TypeHelper.CanImplicitlyConvertTo(InputType, OutputType);
    }
}
