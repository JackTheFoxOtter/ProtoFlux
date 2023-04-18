using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public readonly struct ElementPath<E> : IEquatable<ElementPath<E>>, IComparable<ElementPath<E>>
        where E : class
    {
        public readonly NodeContextPath path;
        public readonly E element;

        public ElementPath(E element)
        {
            this.element = element;
            this.path = default;
        }

        public ElementPath(E element, NodeContextPath path)
        {
            this.path = path;
            this.element = element;
        }

        public ElementPath(E element, params INode[] path)
        {
            this.element = element;
            this.path = new NodeContextPath(path);
        }

        public ElementPath<E> Nest(INode node) => new ElementPath<E>(element, path.Nest(node));

        public bool Equals(ElementPath<E> other)
        {
            if (element is null && !(other.element is null))
                return false;

            if (!element.Equals(other.element))
                return false;

            return path.Equals(other.path);
        }

        public override int GetHashCode()
        {
            var hashCode = new HashCode();

            hashCode.Add(element);
            hashCode.Add(path.GetHashCode());

            return hashCode.ToHashCode();
        }

        public override string ToString()
        {
            if (path.PathLength == 0)
                return element.ToString();
            else
                return path.ToString() + " -> " + element.ToString();
        }

        public int CompareTo(ElementPath<E> other)
        {
            var pathOrder = path.CompareTo(other.path);

            if (pathOrder != 0)
                return pathOrder;

            // if both are nodes, we can compare them based on their index
            if(element is INode nodeA && other.element is INode nodeB)
                return nodeA.IndexInGroup.CompareTo(nodeB.IndexInGroup);

            // We don't have a way to compare the individual elements, just consider them equal
            return 0;
        }
    }
}
