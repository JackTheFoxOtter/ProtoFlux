using System;
using System.Collections.Generic;
using System.Linq;
namespace Spaghett.Core
{
    public partial class NodeGroup
    {
        List<NodeRuntime> runtimes = new List<NodeRuntime>();

        public string Name { get; set; }
        public int RuntimeCount => runtimes.Count;
        public IEnumerable<NodeRuntime> Runtimes => runtimes;
        public NodeRuntime GetRuntime(int index) => runtimes[index];

        public int TotalNodeCount => runtimes.Sum(r => r.NodeCount);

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

        public override string ToString() => $"Node Group \"{Name}\"";
    }
}
