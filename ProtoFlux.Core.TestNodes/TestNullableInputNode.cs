using ProtoFlux.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProtoFlux.Core.TestNodes
{
    [NodeOverload("Testing.NullableArgument")]
    public class TestNullableArgumentNodeInt : VoidNode<ExecutionContext>
    {
        public ObjectArgument<int?> Value;
    }

    [NodeOverload("Testing.NullableArgument")]
    public class TestNullableArgumentNodeFloat : VoidNode<ExecutionContext>
    {
        public ObjectArgument<float?> Value;
    }
}
