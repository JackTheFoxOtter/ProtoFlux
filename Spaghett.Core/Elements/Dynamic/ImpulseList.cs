using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public class ImpulseList
    {
        List<InternalImpulse> impulses = new List<InternalImpulse>();

        class InternalImpulse : IImpulse
        {
            public IAction Target { get; set; }
        }

        public int Count => impulses.Count;

        public IImpulse AddImpulse(IAction target = null)
        {
            var impulse = new InternalImpulse();
            impulse.Target = target;
            impulses.Add(impulse);
            return impulse;
        }

        public void RemoveImpulse() => impulses.RemoveAt(impulses.Count - 1);
        public void Clear() => impulses.Clear();

        public IImpulse GetImpulse(int index) => impulses[index];
        public IAction GetImpulseTarget(int index) => impulses[index].Target;
        public void SetImpulseTarget(int index, IAction target) => impulses[index].Target = target;
    }
}
