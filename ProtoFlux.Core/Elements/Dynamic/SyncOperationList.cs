using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public class SyncOperationList : IOperationList
    {
        public class Operation : ISyncOperation, IListOperation
        {
            public int Index { get; private set; }
            public SyncOperationList List { get; private set; }
            public Node OwnerNode => List.Owner;

            IOperationList IListOperation.List => List;

            public Operation(int index, SyncOperationList list)
            {
                this.Index = index;
                this.List = list;
            }

            public override string ToString() => $"Operation [{Index}] on {OwnerNode} ({GetHashCode()})";
        }

        public Node Owner { get; private set; }
        public int Index { get; private set; }

        public int Count => _operations.Count;

        List<Operation> _operations = new List<Operation>();

        public ISyncOperation AddOperation()
        {
            var operation = new Operation(Count, this);
            _operations.Add(operation);
            return operation;
        }

        public void RemoveOperation() => _operations.RemoveAt(_operations.Count - 1);

        public ISyncOperation GetOperation(int index) => _operations[index];

        public void Clear() => _operations.Clear();

        public SyncOperationList(Node owner, int index)
        {
            this.Owner = owner;
            this.Index = index;
        }

        IOperation IOperationList.AddOperation() => AddOperation();
        IOperation IOperationList.GetOperation(int index) => GetOperation(index);
        bool IOperationList.IsOperationAsync(int index) => false;
    }
}
