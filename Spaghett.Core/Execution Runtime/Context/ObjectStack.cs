using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Runtimes.Execution
{
    public class ObjectStack
    {
        public int Top { get; private set; }
        public int Bottom { get; internal set; }

        object[] stack = new object[1024 * 10];

        int GetPosition(int offset)
        {
            if (offset < 0)
            {
                // read from the top
                var pos = Top + offset;

                if (pos < 0)
                    throw new ArgumentOutOfRangeException("Read location is out of range");

                return pos;
            }
            else
            {
                // read from the bottom
                var pos = stack.Length - Bottom + offset;

                if (pos < Top)
                    throw new ArgumentOutOfRangeException("Read location is out of range");

                return pos;
            }
        }

        public void Push<T>(T obj)
        {
            if (Top == stack.Length - 1 - Bottom)
                throw new Exception($"Stack overflow. Bottom: {Bottom}, Top: {Top}, Size: {stack.Length}");

            stack[Top++] = obj;
        }

        public T Pop<T>()
        {
            if (Top == 0)
                throw new Exception($"Stack underflow. Bottom: {Bottom}, Top: {Top}, Size: {stack.Length}");

            Top--;

            var obj = (T)stack[Top];
            stack[Top] = null;

            return obj;
        }

        public T Read<T>(int offset)
        {
            try
            {
                return (T)stack[GetPosition(offset)];
            }
            catch(InvalidCastException ex)
            {
                var str = new StringBuilder();

                for (int b = 0; b < Bottom; b++)
                    str.AppendLine($"{b} - {stack[GetPosition(b)]}");

                throw new InvalidCastException($"Trying to cast {stack[GetPosition(offset)]?.GetType()} to {typeof(T)}.\n" +
                    $"Offset: {offset}\n" +
                    $"Position: {GetPosition(offset)}\n" +
                    $"Top: {Top}\n" +
                    $"Bottom: {Bottom}\n" +
                    $"Data:\n{str}");
            }
        }

        public void Write<T>(int offset, T obj)
        {
            stack[GetPosition(offset)] = obj;
        }

        public void Pop(int size)
        {
            Top -= size;

            if(Top < 0)
            {
                Top += size;
                throw new InvalidOperationException("Stack underflow");
            }

            // clear the references
            Array.Clear(stack, Top, size);
        }

        public void Store(int size, int offset)
        {
            if (offset < 0)
                throw new ArgumentOutOfRangeException(nameof(offset));

            var pos = stack.Length - Bottom + offset;

            if (pos < Top)
                throw new ArgumentOutOfRangeException(nameof(offset));

            Array.Copy(stack, Top - size, stack, pos, size);

            // clear the previous data
            Array.Clear(stack, Top, size);
            Top -= size;
        }

        public void Load(int size, int offset)
        {
            if (offset < 0)
                throw new ArgumentOutOfRangeException(nameof(offset));

            var newTop = Top + size;
            var pos = stack.Length - Bottom + offset;

            if (newTop > stack.Length - Bottom)
                throw new Exception("Stack overflow");

            if (pos < newTop)
                throw new ArgumentOutOfRangeException(nameof(offset));

            Array.Copy(stack, pos, stack, Top, size);

            Top = newTop;
        }

        public void Allocate(int count)
        {
            Bottom += count;

            if(Bottom > stack.Length - Top)
            {
                Bottom -= count;
                throw new InvalidOperationException("Stack overflow");
            }    
        }

        public void DeAllocate(int size)
        {
            Bottom -= size;

            if (Bottom < 0)
            {
                Bottom += size;
                throw new InvalidOperationException("Stack underflow");
            }

            Array.Clear(stack, stack.Length - Bottom - size, size);
        }
    }
}
