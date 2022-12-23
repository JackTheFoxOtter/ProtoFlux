using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core.Tests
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
    }
}
