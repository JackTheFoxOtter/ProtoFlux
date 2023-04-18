using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public class NodeEnumerationContext
    {
        HashSet<NodeGroup> enteredGroups = new HashSet<NodeGroup>();
        List<INestedNode> nodePath = new List<INestedNode>();

        public int CurrentDepth => nodePath.Count;

        public INestedNode GetNodePath(int index) => nodePath[index];

        public void Begin(NodeGroup group)
        {
            if (enteredGroups.Count > 0)
                throw new InvalidOperationException("Cannot begin context, already has entered groups");

            enteredGroups.Add(group);
        }

        public void End()
        {
            if (nodePath.Count > 0)
                throw new InvalidOperationException("Cannot end context, node path is not empty");

            enteredGroups.Clear();
        }

        public bool TryEnterNestedNode(INestedNode node)
        {
            if (enteredGroups.Add(node.TargetRuntime.Group))
            {
                nodePath.Add(node);
                return true;
            }

            return false;
        }

        public void ExitNestedNode(INestedNode node)
        {
            if (!enteredGroups.Remove(node.TargetRuntime.Group))
                throw new InvalidOperationException("Currently not in the node");

            nodePath.RemoveAt(nodePath.Count - 1);
        }
    }
}
