using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    public delegate void DisplayHandler<C, T>(T value, C context);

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
}
