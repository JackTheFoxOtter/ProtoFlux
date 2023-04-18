using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public class ObjectOutputList<T> : IOutputList
    {
        List<ListObjectOutput<T>> _outputs = new List<ListObjectOutput<T>>();

        public Node Owner { get; private set; }

        public int Count => _outputs.Count;

        public ListObjectOutput<T> AddOutput()
        {
            var output = new ListObjectOutput<T>(Count, this);
            _outputs.Add(output);
            return output;
        }

        public void Clear() => _outputs.Clear();

        public ListObjectOutput<T> GetOutput(int index) => _outputs[index];
        IOutput IOutputList.GetOutput(int index) => _outputs[index];
        public DataClass GetOutputClass(int index) => DataClass.Object;
        public Type GetOutputType(int index) => typeof(T);

        IListOutput IOutputList.AddOutput() => AddOutput();

        public void RemoveOutput() => _outputs.RemoveAt(_outputs.Count - 1);

        public ObjectOutputList(Node owner)
        {
            Owner = owner;
        }
    }
}
