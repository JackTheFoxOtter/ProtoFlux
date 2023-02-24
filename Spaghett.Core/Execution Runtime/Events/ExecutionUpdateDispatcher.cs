using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution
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
            public int CompareTo(UpdateNode other) => path.CompareTo(other.path);

            public override int GetHashCode() => HashCode.Combine(path, receiver);
        }

        SortedDictionary<int, SortedSet<UpdateNode>> updateBuckets = new SortedDictionary<int, SortedSet<UpdateNode>>();

        public void RegisterNode(NodeContextPath path, IExecutionUpdateReceiver<C> node, int bucket)
        {
            if(!updateBuckets.TryGetValue(bucket, out var receivers))
            {
                receivers = new SortedSet<UpdateNode>();
                updateBuckets.Add(bucket, receivers);
            }

            receivers.Add(new UpdateNode(path, node));
        }

        public void UnregisterNode(NodeContextPath path, IExecutionUpdateReceiver<C> node, int bucket)
        {
            if (!updateBuckets.TryGetValue(bucket, out var receivers))
                throw new InvalidOperationException($"There is no {bucket} bucket");

            if (!receivers.Remove(new UpdateNode(path, node)))
                throw new InvalidOperationException($"Given node at given context path does not exist in the bucket");
        }

        public void UpdateAllBuckets(ExecutionRuntime<C> runtime, C context)
        {
            runtime.BeginStackFrame(context);
            context.PinFrame();

            var current = new NodeContextPath();

            foreach(var bucket in updateBuckets)
                UpdateBucket(bucket.Value, ref current, context);

            context.MoveToContext(current, new NodeContextPath());
            context.UnpinFrame();
            runtime.EndStackFrame(context);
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

        void UpdateBucket(SortedSet<UpdateNode> list, ref NodeContextPath current, C context)
        {
            foreach (var node in list)
            {
                context.MoveToContext(current, node.path);
                current = node.path;

                node.receiver.Update(context);
            }
        }
    }
}
