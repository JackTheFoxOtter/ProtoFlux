using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Class)]
    public class PossibleContinuationsAttribute : Attribute
    {
        public IEnumerable<string> Continuations => continuations;

        public bool CanContinueTo(string str) => continuations.Contains(str);

        HashSet<string> continuations = new HashSet<string>();

        public PossibleContinuationsAttribute(params string[] continuations)
        {
            foreach (var c in continuations)
                this.continuations.Add(c);
        }
    }
}
