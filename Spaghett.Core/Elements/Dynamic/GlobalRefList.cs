using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public class GlobalRefList
    {
        List<IGlobalRef> globalRefs = new List<IGlobalRef>();

        public Node OwnerNode { get; private set; }
        public int Count => globalRefs.Count;

        public GlobalRefList(Node ownerNode)
        {
            this.OwnerNode = ownerNode;
        }

        class InternalGlobalRef<T> : GlobalRef<T>
        {
            public InternalGlobalRef(GlobalRefList list, int index) : base(list.OwnerNode, index)
            {
                List = list;
            }

            public GlobalRefList List { get; private set; }
        }

        public IGlobalRef<T> AddGlobalRef<T>(Global<T> binding = null)
        {
            var globalRef = new InternalGlobalRef<T>(this, Count);

            if(binding != null)
                globalRef.Global = binding;

            return globalRef;
        }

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
