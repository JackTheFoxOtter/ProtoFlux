using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public readonly struct NodeContextPath : IEquatable<NodeContextPath>
    {
        public int PathLength => path?.Length ?? 0;

        /// <summary>
        /// The path of individual nodes (typically nested nodes) towards particular context
        /// </summary>
        readonly INode[] path;

        public NodeContextPath(INode[] path)
        {
            if (path != null && path.Length == 0)
                this.path = null;
            else
                this.path = path;
        }

        public NodeContextPath Nest(INode node)
        {
            var newPath = new INode[PathLength + 1];

            if (PathLength > 0)
                Array.Copy(path, 0, newPath, 1, PathLength);

            newPath[0] = node;

            return new NodeContextPath(newPath);
        }

        public bool Equals(NodeContextPath other)
        {
            if (other.path == null)
                return path == null;

            if (path.Length != other.path.Length)
                return false;

            for (int i = 0; i < path.Length; i++)
                if (!path[i].Equals(other.path[i]))
                    return false;

            return true;
        }

        public override int GetHashCode()
        {
            if (path == null)
                return 0;

            var hashCode = new HashCode();

            foreach (var node in path)
                hashCode.Add(node);

            return hashCode.ToHashCode();
        }

        public override string ToString()
        {
            if(path == null)
                return string.Empty;
            else
                return string.Join(" -> ", path.Select(n => n.ToString()));
        }
    }
}
