using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    public delegate void DisplayHandler<C, T>(T value, C context);
    public delegate void ImpulseDisplayHandler<C>(C context);

    [NodeOverload("Core.Display")]
    public class ExternalValueDisplay<C, T> : VoidNode<C>, IExecutionChangeListener<C>
        where T : unmanaged
        where C : ExtendedExecutionContext<C>
    {
        [ChangeListener]
        [ConditionalInput]
        public ValueInput<T> Input;

        public DisplayHandler<C, T> OnDisplay;

        public void Changed(C context)
        {
            var value = Input.Evaluate(context);

            OnDisplay?.Invoke(value, context);
        }
    }

    [NodeOverload("Core.Display")]
    public class ExternalObjectDisplay<C, T> : VoidNode<C>, IExecutionChangeListener<C>
        where C : ExtendedExecutionContext<C>
    {
        [ChangeListener]
        [ConditionalInput]
        public ObjectInput<T> Input;

        public DisplayHandler<C, T> OnDisplay;

        public void Changed(C context)
        {
            var value = Input.Evaluate(context);

            OnDisplay?.Invoke(value, context);
        }
    }

    public class ExternalImpulseDisplay<C> : ActionNode<C>
        where C : ExecutionContext
    {
        public ImpulseDisplayHandler<C> OnPulsed;

        protected override IOperation Run(C context)
        {
            OnPulsed?.Invoke(context);
            return null;
        }
    }

    public class ExternalImpulseDisplay : ExternalImpulseDisplay<ExecutionContext>
    {

    }
}
