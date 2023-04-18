using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public class CallList : IImpulseList
    {
        List<InternalCall> calls = new List<InternalCall>();

        class InternalCall : ICall
        {
            public ISyncOperation Target { get; set; }
            public ImpulseType ImpulseType => ImpulseType.Call;

            IOperation IImpulse.Target
            {
                get => Target;
                set => Target = (ISyncOperation)value;
            }
        }

        public int Count => calls.Count;

        public IImpulse AddImpulse(IOperation target = null)
        {
            if (target is ISyncOperation syncOperation)
            {
                var impulse = new InternalCall();
                impulse.Target = syncOperation;
                calls.Add(impulse);
                return impulse;
            }
            else if (target is null)
            {
                var impulse = new InternalCall();
                calls.Add(impulse);
                return impulse;
            }
            else
                throw new ArgumentException("Invalid target operation: " + target);
        }

        public void RemoveImpulse() => calls.RemoveAt(calls.Count - 1);
        public void Clear() => calls.Clear();

        public IImpulse GetImpulse(int index) => calls[index];
        public ImpulseType GetImpulseType(int index) => ImpulseType.Call;
        public IOperation GetImpulseTarget(int index) => calls[index].Target;
        public void SetImpulseTarget(int index, IOperation target) => calls[index].Target = (ISyncOperation)target;
    }
}
