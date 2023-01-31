using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    public abstract class WriteBase<C, T> : ActionNode<C>
        where C : ExecutionContext
    {
        public Continuation OnWritten;
        public Continuation OnFail;

        protected abstract IVariable<C, T> GetVariable(C context);
        protected abstract T GetValue(IVariable<C, T> variable, C context);

        public override void Run(C context)
        {
            var variable = GetVariable(context);

            if (variable?.Write(GetValue(variable, context), context) ?? false)
                context.ContinueWith(OnWritten);
            else
                context.ContinueWith(OnFail);
        }
    }

    [NodeOverload("Core.DirectWrite")]
    public class DirectValueWrite<C, T> : WriteBase<C, T>
        where C : ExecutionContext
        where T : unmanaged
    {
        public Reference<IVariable<C, T>> Variable;
        public ValueInput<T> Value;

        protected sealed override IVariable<C, T> GetVariable(C context) => Variable.Target;
        protected sealed override T GetValue(IVariable<C, T> variable, C context) => Value.Evaluate(context);
    }

    [NodeOverload("Core.Write")]
    public class DirectObjectWrite<C, T> : WriteBase<C, T>
        where C : ExecutionContext
    {
        public Reference<IVariable<C, T>> Variable;
        public ObjectInput<T> Value;

        protected sealed override IVariable<C, T> GetVariable(C context) => Variable.Target;
        protected sealed override T GetValue(IVariable<C, T> variable, C context) => Value.Evaluate(context);
    }

    [NodeOverload("Core.Write")]
    public class ValueWrite<C, T> : WriteBase<C, T>
        where C : ExecutionContext
        where T : unmanaged
    {
        public ObjectInput<IVariable<C, T>> Variable;
        public ValueInput<T> Value;

        protected sealed override IVariable<C, T> GetVariable(C context) => Variable.Evaluate(context);
        protected sealed override T GetValue(IVariable<C, T> variable, C context) => Value.Evaluate(context);
    }

    [NodeOverload("Core.Write")]
    public class ObjectWrite<C, T> : WriteBase<C, T>
    where C : ExecutionContext
    {
        public ObjectInput<IVariable<C, T>> Variable;
        public ObjectInput<T> Value;

        protected sealed override IVariable<C, T> GetVariable(C context) => Variable.Evaluate(context);
        protected sealed override T GetValue(IVariable<C, T> variable, C context) => Value.Evaluate(context);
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
