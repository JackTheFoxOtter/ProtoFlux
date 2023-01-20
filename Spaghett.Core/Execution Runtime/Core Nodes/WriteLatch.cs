using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{
    [NodeOverload("Core.WriteLatch")]
    public class ValueWriteLatch<C, T> : VoidNode<C>
        where C : ExecutionContext
        where T : unmanaged
    {
        public Reference<IVariable<C, T>> Variable;

        public ValueInput<T> SetValue;
        public ValueInput<T> ResetValue;

        public Impulse OnSet;
        public Impulse OnReset;
        public Impulse OnFail;

        public readonly Spaghett.Core.Action Set;
        public readonly Spaghett.Core.Action Reset;

        public void DoSet(C context)
        {
            if (Variable.Target == null)
                context.ContinueWith(OnFail);
            else
            {
                Variable.Target.Write(SetValue.Evaluate(context), context);
                context.ContinueWith(OnSet);
            }
        }

        public void DoReset(C context)
        {
            if (Variable.Target == null)
                context.ContinueWith(OnFail);
            else
            {
                Variable.Target.Write(ResetValue.Evaluate(context), context);
                context.ContinueWith(OnReset);
            }
        }
    }

    [NodeOverload("Core.WriteLatch")]
    public class ObjectWriteLatch<C, T> : VoidNode<C>
    where C : ExecutionContext
    {
        public Reference<IVariable<C, T>> Variable;

        public ObjectInput<T> SetValue;
        public ObjectInput<T> ResetValue;

        public Impulse OnSet;
        public Impulse OnReset;
        public Impulse OnFail;

        public readonly Spaghett.Core.Action Set;
        public readonly Spaghett.Core.Action Reset;

        public void DoSet(C context)
        {
            if (Variable.Target == null)
                context.ContinueWith(OnFail);
            else
            {
                Variable.Target.Write(SetValue.Evaluate(context), context);
                context.ContinueWith(OnSet);
            }
        }

        public void DoReset(C context)
        {
            if (Variable.Target == null)
                context.ContinueWith(OnFail);
            else
            {
                Variable.Target.Write(ResetValue.Evaluate(context), context);
                context.ContinueWith(OnReset);
            }
        }
    }

    public class ValueWriteLatch<T> : ValueWriteLatch<ExecutionContext, T>
    where T : unmanaged
    {

    }

    public class ObjectWriteLatch<T> : ObjectWriteLatch<ExecutionContext, T>
    {

    }
}
