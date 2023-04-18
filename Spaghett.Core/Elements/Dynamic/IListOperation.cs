using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public interface IListOperation : IOperation
    {
        int Index { get; }
        IOperationList List { get; }
    }
}
