using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public interface IOperationList
    {
        int Count { get; }
        IOperation AddOperation();
        void RemoveOperation();
        IOperation GetOperation(int index);
        bool IsOperationAsync(int index);
        void Clear();
    }
}
