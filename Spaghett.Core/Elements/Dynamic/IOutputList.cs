using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public interface IOutputList
    {
        Node Owner { get; }
        int Count { get; }
        IOutput GetOutput(int index);
        Type GetOutputType(int index);
        DataClass GetOutputClass(int index);
        IListOutput AddOutput();
        void RemoveOutput();
        void Clear();
    }
}
