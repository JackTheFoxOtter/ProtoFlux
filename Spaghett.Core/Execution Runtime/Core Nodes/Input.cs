using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    [ChangeSource]
    [NodeOverload("Core.Input")]
    public class ValueInput<C, T> : ValueFunctionNode<C, T>
        where C : ExtendedExecutionContext<C>
        where T : unmanaged
    {
        public T Value { get; private set; }

        public void SetValue(T value, C context)
        {
            this.Value = value;

            context.Changes.OutputChanged(new ElementPath<IOutput>(this, context.CaptureContextPath()));
        }

        protected override T Compute(C context) => Value;
    }

    [ChangeSource]
    [NodeOverload("Core.Input")]
    public class ObjectInput<C, T> : ObjectFunctionNode<C, T>
        where C : ExtendedExecutionContext<C>
    {
        public T Value { get; private set; }

        public void SetValue(T value, C context)
        {
            this.Value = value;

            context.Changes.OutputChanged(new ElementPath<IOutput>(this, context.CaptureContextPath()));
        }

        protected override T Compute(C context) => Value;
    }
}
