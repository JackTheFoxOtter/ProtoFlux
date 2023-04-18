using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public interface IListOutput : IOutput
    {
        int Index { get; }
        IOutputList List { get; }
    }

    public class ListValueOutput<T> : ValueOutput<T>, IListOutput
        where T : unmanaged
    {
        public IOutputList List { get; private set; }
        public int Index { get; private set; }

        public ListValueOutput(int index, IOutputList list) : base(list.Owner)
        {
            Index = index;
            List = list;
        }
    }

    public class ListObjectOutput<T> : ObjectOutput<T>, IListOutput
    {
        public IOutputList List { get; private set; }
        public int Index { get; internal set; }

        public ListObjectOutput(int index, IOutputList list) : base(list.Owner)
        {
            Index = index;
            List = list;
        }
    }

    public class OutputList : IOutputList
    {
        public Node Owner { get; private set; }

        List<IOutput> _outputs = new List<IOutput>();

        public OutputList(Node owner)
        {
            this.Owner = owner;
        }

        public int Count => _outputs.Count;

        public IOutput GetOutput(int index) => _outputs[index];
        public DataClass GetOutputClass(int index) => _outputs[index].OutputDataClass;
        public Type GetOutputType(int index) => _outputs[index].OutputType;

        public IListOutput AddOutputAuto(Type type)
        {
            if (type.IsValueType)
                return (IListOutput)typeof(OutputList).GetMethod("AddValueOutput").MakeGenericMethod(type).Invoke(this, null);
            else
                return (IListOutput)typeof(OutputList).GetMethod("AddObjectOutput").MakeGenericMethod(type).Invoke(this, null);
        }

        public ListValueOutput<T> AddValueOutput<T>() where T : unmanaged
        {
            var output = new ListValueOutput<T>(_outputs.Count, this);
            _outputs.Add(output);
            return output;
        }

        public ListObjectOutput<T> AddObjectOutput<T>()
        {
            var output = new ListObjectOutput<T>(_outputs.Count, this);
            _outputs.Add(output);
            return output;
        }

        public ListValueOutput<T> GetValueOutput<T>(int index) where T : unmanaged => (ListValueOutput<T>)_outputs[index];
        public ListObjectOutput<T> GetObjectOutput<T>(int index) => (ListObjectOutput<T>)_outputs[index];

        public void RemoveOutput() => _outputs.RemoveAt(_outputs.Count - 1);

        public void Clear() => _outputs.Clear();

        public IListOutput AddOutput() => throw new NotSupportedException("Cannot add output to variable OutputList without specifying type");
    }
}
