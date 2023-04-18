using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public class ContinuationList : IImpulseList
    {
        List<InternalContinuation> continuations = new List<InternalContinuation>();

        class InternalContinuation : IContinuation
        {
            public IOperation Target { get; set; }
            public ImpulseType ImpulseType => ImpulseType.Continuation;
        }

        public int Count => continuations.Count;

        public IImpulse AddImpulse(IOperation target = null)
        {
            var impulse = new InternalContinuation();
            impulse.Target = target;
            continuations.Add(impulse);
            return impulse;
        }

        public void RemoveImpulse() => continuations.RemoveAt(continuations.Count - 1);
        public void Clear() => continuations.Clear();

        public IImpulse GetImpulse(int index) => continuations[index];
        public ImpulseType GetImpulseType(int index) => ImpulseType.Continuation;
        public IOperation GetImpulseTarget(int index) => continuations[index].Target;
        public void SetImpulseTarget(int index, IOperation target) => continuations[index].Target = target;
    }
}
