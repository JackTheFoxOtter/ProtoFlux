using System;
using System.Collections.Generic;
using System.Linq;
namespace ProtoFlux.Core
{
    public partial class NodeGroup
    {
        List<NodeRuntime> runtimes = new List<NodeRuntime>();

        public string Name { get; set; }
        public int RuntimeCount => runtimes.Count;
        public IEnumerable<NodeRuntime> Runtimes => runtimes;
        public NodeRuntime GetRuntime(int index) => runtimes[index];

        public int TotalNodeCount => runtimes.Sum(r => r.NodeCount);

        int _nodeAllocationCount;

        internal int GetNodeAllocationIndex() => _nodeAllocationCount++;

        public NodeGroup(string name)
        {
            Name = name;
        }

        public R AddRuntime<R>() where R : NodeRuntime, new()
        {
            var runtime = new R();
            runtime.Init(this);
            runtimes.Add(runtime);
            return runtime;
        }

        public R GetRuntime<R>() where R : NodeRuntime
        {
            foreach(var runtime in runtimes)
                if(runtime is R typedRuntime)
                    return typedRuntime;

            return null;
        }

        #region ENUMERATING

        public void ForeachNode<T>(NodeEnumerationAction<T> action, bool cache) where T : INode =>
            ForeachNode<T>(action, new NodeEnumerationContext(), cache);

        public void ForeachNode<T>(NodeEnumerationAction<T> action, NodeEnumerationContext context, bool cache)
            where T : INode
        {
            context.Begin(this);

            foreach (var runtime in runtimes)
                runtime.ForeachNode<T>(action, context, cache);

            context.End();
        }

        #endregion

        public override string ToString() => $"Node Group \"{Name}\"";
    }
}
