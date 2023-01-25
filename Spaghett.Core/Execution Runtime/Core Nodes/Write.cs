using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    [NodeOverload("Core.DirectWrite")]
    public class DirectValueWrite<C, T> : ActionNode<C>
        where C : ExecutionContext
        where T : unmanaged
    {
        public Reference<IVariable<C, T>> Variable;
        public ValueInput<T> Value;

        public Impulse OnWritten;
        public Impulse OnFail;

        public override void Run(C context)
        {
            var variable = Variable.Target;

            if (variable?.Write(Value.Evaluate(context), context) ?? false)
                context.ContinueWith(OnWritten);
            else
                context.ContinueWith(OnFail);
        }
    }

    [NodeOverload("Core.Write")]
    public class DirectObjectWrite<C, T> : ActionNode<C>
        where C : ExecutionContext
    {
        public Reference<IVariable<C, T>> Variable;
        public ObjectInput<T> Value;

        public Impulse OnWritten;
        public Impulse OnFail;

        public override void Run(C context)
        {
            var variable = Variable.Target;

            if (variable?.Write(Value.Evaluate(context), context) ?? false)
                context.ContinueWith(OnWritten);
            else
                context.ContinueWith(OnFail);
        }
    }

    [NodeOverload("Core.Write")]
    public class ValueWrite<C, T> : ActionNode<C>
        where C : ExecutionContext
        where T : unmanaged
    {
        public ObjectInput<IVariable<C, T>> Variable;
        public ValueInput<T> Value;

        public Impulse OnWritten;
        public Impulse OnFail;

        public override void Run(C context)
        {
            var variable = Variable.Evaluate(context);

            if (variable?.Write(Value.Evaluate(context), context) ?? false)
                context.ContinueWith(OnWritten);
            else
                context.ContinueWith(OnFail);
        }
    }

    [NodeOverload("Core.Write")]
    public class ObjectWrite<C, T> : ActionNode<C>
    where C : ExecutionContext
    {
        public ObjectInput<IVariable<C, T>> Variable;
        public ObjectInput<T> Value;

        public Impulse OnWritten;
        public Impulse OnFail;

        public override void Run(C context)
        {
            var variable = Variable.Evaluate(context);

            if (variable?.Write(Value.Evaluate(context), context) ?? false)
                context.ContinueWith(OnWritten);
            else
                context.ContinueWith(OnFail);
        }
    }

    public class DirectValueWrite<T> : DirectValueWrite<ExecutionContext, T>
        where T : unmanaged
    {

    }

    public class DirectObjectWrite<T> : DirectObjectWrite<ExecutionContext, T>
    {

    }

    public class ValueWrite<T> : ValueWrite<ExecutionContext, T>
        where T : unmanaged
    {

    }

    public class ObjectWrite<T> : ObjectWrite<ExecutionContext, T>
    {

    }
}
