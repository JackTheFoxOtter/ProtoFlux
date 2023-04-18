using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.Execution
{
    internal readonly struct LocalNodeData
    {
        public readonly int index;
        public readonly bool isImplicit;
        public readonly int valueStart;
        public readonly int valueSize;
        public readonly int objectStart;
        public readonly int objectSize;

        public LocalNodeData(int index, bool isImplicit, int valueStart, int valueSize, int objectStart, int objectSize)
        {
            this.index = index;
            this.isImplicit = isImplicit;
            this.valueStart = valueStart;
            this.valueSize = valueSize;
            this.objectStart = objectStart; 
            this.objectSize = objectSize;
        }

        public override string ToString() => $"Index: {index}, Implicit: {isImplicit}, ValueStart: {valueStart}, ValueSize: {valueSize}, " +
            $"ObjectStart: {objectStart}, ObjectSize: {objectSize}";
    }
}
