using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution
{
    public class ExecutionUpdateDispatcher<C>
        where C : ExecutionContext
    {
        readonly struct UpdateNode : IComparable<UpdateNode>, IEquatable<UpdateNode>
        {
            public readonly NodeContextPath path;
            public readonly IExecutionUpdateReceiver<C> receiver;

            public UpdateNode(NodeContextPath path, IExecutionUpdateReceiver<C> receiver)
            {
                this.path = path;
                this.receiver = receiver;
            }

            public bool Equals(UpdateNode other) => receiver == other.receiver && path.Equals(other.path);
            public int CompareTo(UpdateNode other)
            {
                var order = path.CompareTo(other.path);

                if (order != 0)
                    return order;

                // SortedSet will consider any items that have same order as the same item, even if the items
                // do not actually equal. Therefore we must make sure that if the path is the same, the nodes
                // are still deterministically sorted based on their allocation index in the group
                // this index is unchanging
                return receiver.AllocationIndex.CompareTo(other.receiver.AllocationIndex);
            }

            public override int GetHashCode() => HashCode.Combine(path, receiver);
        }

        public bool IsEmpty => updateBuckets.Count == 0;
        public int UpdateBucketCount => updateBuckets.Count;
        public int TotalUpdateNodes => updateBuckets.Sum(b => b.Value.Count);

        public event Action FirstNodeRegistered;
        public event Action BecameEmpty;

        SortedDictionary<int, SortedSet<UpdateNode>> updateBuckets = new SortedDictionary<int, SortedSet<UpdateNode>>();

        public void RegisterNode(NodeContextPath path, IExecutionUpdateReceiver<C> node, int bucket)
        {
            var isEmpty = IsEmpty;

            if(!updateBuckets.TryGetValue(bucket, out var receivers))
            {
                receivers = new SortedSet<UpdateNode>();
                updateBuckets.Add(bucket, receivers);
            }

            if (!receivers.Add(new UpdateNode(path, node)))
                throw new InvalidOperationException($"Node has already been registered for updates in bucket {bucket} at path {path}: {node}.");

            // We registered out first node
            if (isEmpty)
                FirstNodeRegistered?.Invoke();
        }

        public void UnregisterNode(NodeContextPath path, IExecutionUpdateReceiver<C> node, int bucket)
        {
            if (!updateBuckets.TryGetValue(bucket, out var receivers))
                throw new InvalidOperationException($"There is no {bucket} bucket");

            if (!receivers.Remove(new UpdateNode(path, node)))
                throw new InvalidOperationException($"Given node at given context path does not exist in the bucket");

            if (receivers.Count == 0)
            {
                updateBuckets.Remove(bucket);

                if (IsEmpty)
                    BecameEmpty?.Invoke();
            }
        }

        public int UpdateAllBuckets(ExecutionRuntime<C> runtime, C context)
        {
            runtime.BeginStackFrame(context);
            context.PinFrame();

            var current = new NodeContextPath();

            int count = 0;

            foreach(var bucket in updateBuckets)
                count += UpdateBucket(bucket.Value, ref current, context);

            context.MoveToContext(current, new NodeContextPath());
            context.UnpinFrame();
            runtime.EndStackFrame(context);

            return count;
        }

        public void UpdateBucket(int bucket, ExecutionRuntime<C> runtime, C context)
        {
            if (!updateBuckets.TryGetValue(bucket, out var receivers))
                throw new InvalidOperationException($"Bucket {bucket} doesn't exist");

            runtime.BeginStackFrame(context);
            context.PinFrame();

            var current = new NodeContextPath();

            UpdateBucket(receivers, ref current, context);

            context.MoveToContext(current, new NodeContextPath());
            context.UnpinFrame();
            runtime.EndStackFrame(context);
        }

        int UpdateBucket(SortedSet<UpdateNode> list, ref NodeContextPath current, C context)
        {
            foreach (var node in list)
            {
                context.MoveToContext(current, node.path);
                current = node.path;

                node.receiver.Update(context);
            }

            return list.Count;
        }
    }
}
