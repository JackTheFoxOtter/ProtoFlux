using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public class ListGlobalRef<T> : GlobalRef<T>
    {
        public ListGlobalRef(GlobalRefList list, int index) : base(list.OwnerNode, index)
        {
            List = list;
        }

        public GlobalRefList List { get; private set; }
    }

    public class GlobalRefList
    {
        List<IGlobalRef> globalRefs = new List<IGlobalRef>();

        public Node OwnerNode { get; private set; }
        public int Index { get; private set; }
        public int Count => globalRefs.Count;

        public GlobalRefList(Node owner, int index)
        {
            this.Index = index;
            this.OwnerNode = owner;
        }

        public IGlobalRef<T> AddGlobalRef<T>(Global<T> binding = null)
        {
            var globalRef = new ListGlobalRef<T>(this, Count);

            globalRefs.Add(globalRef);

            if(binding != null)
                globalRef.Global = binding;

            return globalRef;
        }

        public void SetGlobalRefBinding<T>(int index, Global<T> binding) => GetGlobalRef<T>(index).Global = binding;

        public IGlobalRef GetUntypedGlobalRef(int index) => globalRefs[index];
        public IGlobalRef<T> GetGlobalRef<T>(int index) => (IGlobalRef<T>)globalRefs[index];
        
        public void RemoveGlobalRef()
        {
            if (globalRefs.Count == 0)
                throw new InvalidOperationException("GlobalRefList has no global refs");

            globalRefs[globalRefs.Count - 1].ClearReference();
            globalRefs.RemoveAt(globalRefs.Count - 1);
        }

        public void Clear()
        {
            foreach (var globalRef in globalRefs)
                globalRef.ClearReference();

            globalRefs.Clear();
        }
    }
}
