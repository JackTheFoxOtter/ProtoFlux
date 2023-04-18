using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public class MixedOperationList : IOperationList
    {
        public abstract class Operation : IOperation, IListOperation
        {
            public int Index { get; private set; }
            public MixedOperationList List { get; private set; }
            public Node OwnerNode => List.Owner;
            public abstract bool IsAsync { get; }

            IOperationList IListOperation.List => List;

            public Operation(int index, MixedOperationList list)
            {
                this.Index = index;
                this.List = list;
            }

            public override string ToString() => $"{(IsAsync ? "Async" : "Sync")} Operation [{Index}] on {OwnerNode} ({GetHashCode()})";
        }

        public class SyncOperation : Operation, ISyncOperation
        {
            public SyncOperation(int index, MixedOperationList list) : base(index, list) {  }

            public override bool IsAsync => false;
        }

        public class AsyncOperation : Operation, IAsyncOperation
        {
            public AsyncOperation(int index, MixedOperationList list) : base(index, list) { }

            public override bool IsAsync => true;
        }

        public Node Owner { get; private set; }
        public int Index { get; private set; }

        public int Count => _operations.Count;

        List<Operation> _operations = new List<Operation>();

        public ISyncOperation AddSyncOperation()
        {
            var operation = new SyncOperation(Count, this);
            _operations.Add(operation);
            return operation;
        }

        public IAsyncOperation AddAsyncOperation()
        {
            var operation = new AsyncOperation(Count, this);
            _operations.Add(operation);
            return operation;
        }

        public void RemoveOperation() => _operations.RemoveAt(_operations.Count - 1);
        public IOperation GetOperation(int index) => _operations[index];
        public bool IsOperationAsync(int index) => _operations[index].IsAsync;

        public void Clear() => _operations.Clear();

        public MixedOperationList(Node owner, int index)
        {
            this.Owner = owner;
            this.Index = index;
        }

        IOperation IOperationList.AddOperation() => throw new NotSupportedException("Cannot use AddOperation, because type of operation must be specified for the mixed list");
    }
}
