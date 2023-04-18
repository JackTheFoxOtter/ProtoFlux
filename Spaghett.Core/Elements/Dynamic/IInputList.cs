using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public interface IInputList
    {
        int Count { get; }

        IOutput GetInputSource(int index);
        void AddInput(IOutput source);
        void SetInputSource(int index, IOutput source);
        void RemoveInput();
        void Clear();
        Type GetInputType(int index);
        DataClass GetDataClass(int index);
        object GetDefaultValue(int index);
    }
}
