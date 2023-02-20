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
    public abstract class ExternalValueInput<C, T> : ValueFunctionNode<C, T>, IScopeEventListener<C>
        where C : ExtendedExecutionContext<C>
        where T : unmanaged
    {
        public T Value { get; private set; }

        public abstract void AddedToScope(C context);
        public abstract void RemovedFromScope(C context);

        public void SetValue(T value, C context)
        {
            this.Value = value;

            context.Changes.OutputChanged(new ElementPath<IOutput>(this, context.CaptureContextPath()));
        }

        protected override T Compute(C context) => Value;
    }

    [ChangeSource]
    [NodeOverload("Core.Input")]
    public abstract class ExternalObjectInput<C, T> : ObjectFunctionNode<C, T>, IScopeEventListener<C>
        where C : ExtendedExecutionContext<C>
    {
        public T Value { get; private set; }

        public abstract void AddedToScope(C context);
        public abstract void RemovedFromScope(C context);

        public void SetValue(T value, C context)
        {
            this.Value = value;

            context.Changes.OutputChanged(new ElementPath<IOutput>(this, context.CaptureContextPath()));
        }

        protected override T Compute(C context) => Value;
    }
}
