using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution.Nodes
{
    // These relays force continuous updates

    [NodeCategory("Utility")]
    [NodeName("Continuous Relay")]
    [ContinuouslyChanging]
    [NodeOverload("Core.ContinuouslyChangingRelay")]
    [OldNodeName("ContinouslyChangingValueRelay")]
    public class ContinuouslyChangingValueRelay<T> : ValueFunctionNode<ExecutionContext, T>
        where T : unmanaged
    {
        public override bool IsPassthrough => true;

        public ValueArgument<T> Input;

        protected override T Compute(ExecutionContext context) => Input.ReadValue(context);
    }

    [NodeCategory("Utility")]
    [NodeName("Continuous Relay")]
    [ContinuouslyChanging]
    [NodeOverload("Core.ContinuouslyChangingRelay")]
    [OldNodeName("ContinouslyChangingObjectRelay")]
    public class ContinuouslyChangingObjectRelay<T> : ObjectFunctionNode<ExecutionContext, T>
    {
        public override bool IsPassthrough => true;

        public ObjectArgument<T> Input;

        protected override T Compute(ExecutionContext context) => Input.ReadObject(context);
    }
}
