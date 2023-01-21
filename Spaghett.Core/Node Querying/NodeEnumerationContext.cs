using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public class NodeEnumerationContext
    {
        HashSet<INestedNode> enteredNodes = new HashSet<INestedNode>();
        List<INestedNode> nodePath = new List<INestedNode>();

        public int CurrentDepth => nodePath.Count;

        public INestedNode GetNodePath(int index) => nodePath[index];

        public bool TryEnterNestedNode(INestedNode node)
        {
            if (enteredNodes.Add(node))
            {
                nodePath.Add(node);
                return true;
            }

            return false;
        }

        public void ExitNestedNode(INestedNode node)
        {
            if (!enteredNodes.Remove(node))
                throw new InvalidOperationException("Currently not in the node");

            nodePath.RemoveAt(nodePath.Count - 1);
        }
    }
}
