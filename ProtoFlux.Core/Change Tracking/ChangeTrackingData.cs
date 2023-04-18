using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    internal class ChangeTrackingData
    {
        public readonly HashSet<NodeGroup> NestedGroups = new HashSet<NodeGroup>();
        public readonly List<ElementPath<INode>> ContinuousChanges = new List<ElementPath<INode>>();
        public readonly Dictionary<ElementPath<IOutput>, OrderedSet<ElementPath<INode>>> ChangeListeners = new Dictionary<ElementPath<IOutput>, OrderedSet<ElementPath<INode>>>();
        public readonly Dictionary<IOutput, ChangeSourceInfo> ExportsInfo = new Dictionary<IOutput, ChangeSourceInfo>();

        public void Sort()
        {
            ContinuousChanges.Sort();
        }

        public void RegisterListener(ElementPath<IOutput> output, ElementPath<INode> node)
        {
            if(!ChangeListeners.TryGetValue(output, out var list))
            {
                list = new OrderedSet<ElementPath<INode>>();
                ChangeListeners.Add(output, list);
            }

            list.Add(node);
        }

        public void Clear()
        {
            NestedGroups.Clear();
            ContinuousChanges.Clear();
            ChangeListeners.Clear();
            ExportsInfo.Clear();
        }

        public override string ToString()
        {
            return $"NestedGroups: {string.Join(", ", NestedGroups)}\n" +
                $"ContinuousChanges:\n{string.Join("\n", ContinuousChanges.Select(v => $"\t{v}"))}\n" +
                $"ChangeListeners:\n{string.Join("\n", ChangeListeners.Select(e => $"\n{e.Key}:\n{string.Join("\n", e.Value.Select(v => $"\t\t{v}"))}"))}";
        }
    }
}
