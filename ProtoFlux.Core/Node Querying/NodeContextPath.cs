using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public readonly struct NodeContextPath : IEquatable<NodeContextPath>, IComparable<NodeContextPath>
    {
        public int PathLength => path?.Length ?? 0;

        /// <summary>
        /// The path of individual nodes (typically nested nodes) towards particular context
        /// </summary>
        readonly INode[] path;

        public INode this[int index] => GetNode(index);

        public INode GetNode(int index)
        {
            if (path == null || index < 0 || index >= path.Length)
                throw new ArgumentOutOfRangeException(nameof(index));

            return path[index];
        }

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

            // A quick reference check. If the paths are the same and share same reference
            // this skips having to equal each element piece by piece
            if (path == other.path)
                return true;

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
                return "(Root)";
            else
                return "(Root) -> " + string.Join(" -> ", path.Select(n => {
                    if (n is INestedNode nested)
                        return nested.TargetGroup.Name;
                    else
                        return n.ToString();
                }));
        }

        public int CompareTo(NodeContextPath other)
        {
            var pathOrder = this.PathLength.CompareTo(other.PathLength);

            if (pathOrder != 0)
                return pathOrder;

            // path lengths are the same, compare each individual element
            for(int i = 0; i < PathLength; i++)
            {
                var a = GetNode(i);
                var b = other.GetNode(i);

                var indexOrder = a.IndexInGroup.CompareTo(b.IndexInGroup);

                if (indexOrder != 0)
                    return indexOrder;
            }

            return 0;
        }

        public int FindSharedRootLength(NodeContextPath other)
        {
            // Quick check. If the path reference equals, then the paths are fully shared and we don't need to do element-wise checks
            if (this.path == other.path)
                return PathLength;

            for(int i = 0; i < PathLength; i++)
            {
                if (i == other.PathLength)
                    return i;

                if (this[i] != other[i])
                    return i;
            }

            return PathLength;
        }
    }
}
