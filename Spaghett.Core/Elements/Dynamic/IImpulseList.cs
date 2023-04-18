using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public interface IImpulseList
    {
        int Count { get; }
        IImpulse AddImpulse(IOperation target = null);
        void RemoveImpulse();
        void Clear();
        ImpulseType GetImpulseType(int index);
        IImpulse GetImpulse(int index);
        IOperation GetImpulseTarget(int index);
        void SetImpulseTarget(int index, IOperation target);
    }
}
