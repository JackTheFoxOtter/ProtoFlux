using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public class OrderedSet<T> : IEnumerable<T>
    {
        public int Count => list.Count;

        List<T> list = new List<T>();
        HashSet<T> set = new HashSet<T>();

        public bool Add(T item)
        {
            if (set.Add(item))
            {
                list.Add(item);
                return true;
            }

            return false;
        }

        public void Clear()
        {
            list.Clear();
            set.Clear();
        }

        public List<T>.Enumerator GetEnumerator() => list.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => this.GetEnumerator();
        IEnumerator<T> IEnumerable<T>.GetEnumerator() => this.GetEnumerator();
    }
}
