using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public abstract class ObjectInputListBase<T> : IInputList
    {
        List<IObjectOutput<T>> inputs = new List<IObjectOutput<T>>();

        public int Count => inputs.Count;

        public DataClass GetDataClass(int index) => DataClass.Object;
        public object GetDefaultValue(int index) => default(T);
        public Type GetInputType(int index) => typeof(T);

        public IOutput GetInputSource(int index) => inputs[index];
        public void SetInputSource(int index, IOutput source) => inputs[index] = (IObjectOutput<T>)source;

        public void AddInput(IObjectOutput<T> source = null) => inputs.Add(source);
        public void AddInput(IOutput source) => AddInput((IObjectOutput<T>)source);
        public void RemoveInput() => inputs.RemoveAt(inputs.Count - 1);
        public void Clear() => inputs.Clear();
    }

    public class ObjectInputList<T> : ObjectInputListBase<T>
    {

    }

    public class ObjectArgumentList<T> : ObjectInputListBase<T>
    {

    }
}
