using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public class ValueOutputList<T> : IOutputList
        where T : unmanaged
    {
        List<ListValueOutput<T>> _outputs = new List<ListValueOutput<T>>();

        public Node Owner { get; private set; }

        public int Count => _outputs.Count;

        public ListValueOutput<T> AddOutput()
        {
            var output = new ListValueOutput<T>(Count, this);
            _outputs.Add(output);
            return output;
        }

        public void Clear() => _outputs.Clear();

        public ListValueOutput<T> GetOutput(int index) => _outputs[index];
        IOutput IOutputList.GetOutput(int index) => _outputs[index];
        public DataClass GetOutputClass(int index) => DataClass.Value;
        public Type GetOutputType(int index) => typeof(T);

        IListOutput IOutputList.AddOutput() => AddOutput();

        public void RemoveOutput() => _outputs.RemoveAt(_outputs.Count - 1);

        public ValueOutputList(Node owner)
        {
            Owner = owner;
        }
    }
}
