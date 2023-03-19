using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public abstract class ValueInputListBase<T> : IInputList
        where T : unmanaged
    {
        List<IOutput<T>> inputs = new List<IOutput<T>>();

        public int Count => inputs.Count;

        public DataClass GetDataClass(int index) => DataClass.Value;
        public object GetDefaultValue(int index) => default(T);
        public Type GetInputType(int index) => typeof(T);

        public IOutput GetInputSource(int index) => inputs[index];
        public void SetInputSource(int index, IOutput source) => inputs[index] = (IOutput<T>)source;

        public void AddInput(IOutput<T> source = null) => inputs.Add(source);
        public void AddInput(IOutput source) => AddInput((IOutput<T>)source);
        public void RemoveInput() => inputs.RemoveAt(inputs.Count - 1);
        public void Clear() => inputs.Clear();
    }


    public class ValueInputList<T> : ValueInputListBase<T>
        where T : unmanaged
    {
        
    }

    public class ValueArgumentList<T> : ValueInputListBase<T>
        where T : unmanaged
    {

    }
}
