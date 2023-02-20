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
        where C : ExecutionContext
        where T : unmanaged
    {
        public T Value { get; private set; }

        public abstract void AddedToScope(C context);
        public abstract void RemovedFromScope(C context);

        public void SetValue(T value)
        {
            this.Value = value;

            NotifyValueChanged();
        }

        protected abstract void NotifyValueChanged();

        protected override T Compute(C context) => Value;
    }

    [ChangeSource]
    [NodeOverload("Core.Input")]
    public abstract class ExternalObjectInput<C, T> : ObjectFunctionNode<C, T>, IScopeEventListener<C>
        where C : ExecutionContext
    {
        public T Value { get; private set; }

        public abstract void AddedToScope(C context);
        public abstract void RemovedFromScope(C context);

        public void SetValue(T value)
        {
            this.Value = value;

            NotifyValueChanged();
        }

        protected abstract void NotifyValueChanged();

        protected override T Compute(C context) => Value;
    }
}
