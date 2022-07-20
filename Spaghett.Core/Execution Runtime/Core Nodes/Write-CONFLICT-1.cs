using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    [NodeOverload("Core.Write")]
    public class ValueWrite<C, T> : ActionNode<C>
        where C : ExecutionContext
        where T : unmanaged
    {
        public Reference<IVariable<C, T>> Variable;
        public ValueInput<T> Value;

        public Impulse OnWritten;
        public Impulse OnFail;

        public override void Run(C context)
        {
            if (Variable.Target == null)
                context.ContinueWith(OnFail);
            else
            {
                Variable.Target.Write(Value.Evaluate(context), context);
                context.ContinueWith(OnWritten);
            }
        }
    }

    [NodeOverload("Core.Write")]
    public class ObjectWrite<C, T> : ActionNode<C>
    where C : ExecutionContext
    {
        public Reference<IVariable<C, T>> Variable;
        public ObjectInput<T> Value;

        public Impulse OnWritten;
        public Impulse OnFail;

        public override void Run(C context)
        {
            if (Variable.Target == null)
                context.ContinueWith(OnFail);
            else
            {
                Variable.Target.Write(Value.Evaluate(context), context);
                context.ContinueWith(OnWritten);
            }
        }
    }

    public class ValueWrite<T> : ValueWrite<ExecutionContext, T>
        where T : unmanaged
    {

    }

    public class ObjectWrite<T> : ObjectWrite<ExecutionContext, T>
    {

    }
}
