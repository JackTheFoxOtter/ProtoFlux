using ProtoFlux.Core;
using ProtoFlux.Runtimes.Execution;
using ProtoFlux.Runtimes.Execution.Nodes.Casts;
using System;

namespace ProtoFlux.Core.TestNodes
{
    [ValueCast(typeof(char), typeof(string))]
    public class TestCast_char_string : ObjectFunctionNode<ExecutionContext, string>, ICast
    {
        public ValueArgument<char> Input;

        public bool IsImplicit => true;
        public Type InputType => typeof(char);

        protected override string Compute(ExecutionContext context) => Input.ReadValue(context).ToString();
    }
}
