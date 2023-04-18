using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core.Tests
{
    internal static class Helper
    {
        public static float Factorial(float n)
        {
            if (n > 1f)
                return n * Factorial(n - 1f);
            else
                return 1f;
        }

        public static void AssertCleanContext(ProtoFlux.Runtimes.Execution.ExecutionContext context, string message = "Expecting Clean")
        {
            Assert.AreEqual(0, context.Values.Top, $"Value Stack Top - {message}");
            Assert.AreEqual(0, context.Values.Bottom, $"Value Stack Bottom - {message}");
            Assert.AreEqual(0, context.Objects.Top, $"Object Stack Top - {message}");
            Assert.AreEqual(0, context.Objects.Bottom, $"Object Stack Bottom - {message}");
        }
    }
}
