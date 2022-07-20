using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public readonly struct ElementRef
    {
        public readonly short index;
        public readonly short listIndex;

        public bool IsDynamic => listIndex >= 0;
        public bool AddToList => IsDynamic && index < 0;

        public ElementRef(int index)
        {
            this.index = (short)index;
            this.listIndex = -1;
        }

        public ElementRef(int listIndex, int index)
        {
            this.index = (short)index;
            this.listIndex = (short)listIndex;
        }
    }
}
