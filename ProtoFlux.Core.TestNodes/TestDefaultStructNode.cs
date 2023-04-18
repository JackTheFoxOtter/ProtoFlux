using ProtoFlux.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core.TestNodes
{
    public readonly struct TestStruct : IEquatable<TestStruct>
    {
        public readonly int x;
        public readonly int y;

        public TestStruct(int x, int y)
        {
            this.x = x; 
            this.y = y;
        }

        public bool Equals(TestStruct other) => x == other.x && y == other.y;

        public static TestStruct operator *(TestStruct a, TestStruct b) => new TestStruct(a.x * b.x, a.y * b.y);
        public static TestStruct operator *(TestStruct a, int b) => new TestStruct(a.x * b, a.y * b);
        public static bool operator ==(TestStruct a, TestStruct b) => a.Equals(b);
        public static bool operator !=(TestStruct a, TestStruct b) => !a.Equals(b);

        public override string ToString() => $"[{x};{y}]";

        public override int GetHashCode()
        {
            int hashCode = 1502939027;
            hashCode = hashCode * -1521134295 + x.GetHashCode();
            hashCode = hashCode * -1521134295 + y.GetHashCode();
            return hashCode;
        }

        public override bool Equals(object obj)
        {
            if(obj is TestStruct other)
                return Equals(other);

            return false;
        }
    }

    public class TestDefaultStructNode : ValueFunctionNode<ExecutionContext, TestStruct>
    {
        public const int MULTIPLIER = 2;
        public static TestStruct DEFAULT => new TestStruct(1, 2);

        public ValueArgument<TestStruct> Value;

        public static TestStruct ValueDefault => DEFAULT;

        protected override TestStruct Compute(ExecutionContext context)
        {
            var value = Value.ReadValue(context);

            return value * MULTIPLIER;
        }
    }

    public class TestDefaultConditionalStructNode : ValueFunctionNode<ExecutionContext, TestStruct>
    {
        public const int MULTIPLIER = 3;
        public static TestStruct DEFAULT => new TestStruct(1, 2);

        public ValueInput<TestStruct> Value;

        public static TestStruct ValueDefault => DEFAULT;

        protected override TestStruct Compute(ExecutionContext context)
        {
            var value = Value.Evaluate(context);

            return value * MULTIPLIER;
        }
    }

    public abstract class TestDefaultStructBase : ValueFunctionNode<ExecutionContext, TestStruct>
    {
        public static TestStruct DEFAULT => new TestStruct(3, 4);
        public static TestStruct ValueDefault => DEFAULT;
    }

    public class TestDefaultStructDerived : TestDefaultStructBase
    {
        public const int MULTIPLIER = 5;
        public ValueInput<TestStruct> Value;

        protected override TestStruct Compute(ExecutionContext context)
        {
            var value = Value.Evaluate(context);

            return value * MULTIPLIER;
        }
    }
}
