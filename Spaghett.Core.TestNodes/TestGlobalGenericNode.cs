using Spaghett.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core.TestNodes
{
    public class TestGlobalGenericNode<T> : ValueFunctionNode<ExecutionContext, T>
        where T : unmanaged
    {
        public readonly GlobalRef<IList<T>> Source;

        protected override T Compute(ExecutionContext context) => context.CurrentScope.ReadGlobal(Source)?.FirstOrDefault() ?? default;

        void OnSourceChanged(IList<T> source, ExecutionContext context)
        {
            Console.WriteLine("Source changed: " + source);
        }
    }
}
