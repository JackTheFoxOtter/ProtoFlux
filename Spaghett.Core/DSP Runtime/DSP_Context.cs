using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;
using ProtoFlux.Runtimes.Execution;

namespace ProtoFlux.Runtimes.DSP
{
    public delegate void DSP_ResultHandler<B>(int resultIndex, B buffer) where B : DSP_Buffer;

    public abstract class DSP_Context<B,C>
        where B : DSP_Buffer
        where C : DSP_Context<B,C>
    {
        public ExecutionContext ExecutionContext { get; set; }
        public DSP_ResultHandler<B> ResultHandler { get; set; }

        List<B> inputBuffers = new List<B>();
        List<B> outputBuffers = new List<B>();
        List<int> sharedOutputBuffers = new List<int>();

        internal void SetResult(int resultIndex, B buffer) => ResultHandler(resultIndex, buffer);

        public B GetInputBuffer(int index) => inputBuffers[index];
        public B GetOutputBuffer(int index) => outputBuffers[index];

        public B TryGetInputBuffer(int index)
        {
            if (inputBuffers.Count <= index)
                return null;

            return inputBuffers[index];
        }

        public B TryGetOutputBuffer(int index)
        {
            if (outputBuffers.Count <= index)
                return null;

            return outputBuffers[index];
        }

        public B TryGetOutputBufferOrReuseInput(int index, Predicate<B> filter)
        {
            var buffer = TryGetOutputBuffer(index);

            if (buffer != null)
                return buffer;

            // try reuse an input buffer
            for(int i = 0; i < inputBuffers.Count; i++)
            {
                buffer = inputBuffers[i];

                if (buffer == null || !filter(buffer))
                    continue;

                // it can be reused. Check if it already has been reused on the outputs though
                bool inUse = false;

                for(int j = 0; j < outputBuffers.Count; j++)
                    if(buffer == outputBuffers[j])
                    {
                        inUse = true;
                        break;
                    }

                if (inUse)
                    continue;

                // found a buffer that can be reused
                SetOutputBuffer(index, buffer);

                // mark it as shared
                while (sharedOutputBuffers.Count <= index)
                    sharedOutputBuffers.Add(-1);

                sharedOutputBuffers[index] = i;

                return buffer;
            }

            // didn't find one
            return null;
        }

        public void SetOutputBuffer(int index, B buffer)
        {
            EnsureOutputBufferCountForIndex(index);
            outputBuffers[index] = buffer;
        }

        public void MapInputBuffers(List<B> buffers)
        {
            if (inputBuffers.Count > 0)
                throw new InvalidOperationException("Input buffers are already mapped, cannot map new set");

            foreach (var buffer in buffers)
                inputBuffers.Add(buffer);
        }

        public void RemapBuffersAndRecycle(int outputIndex, int inputIndex)
        {
            var keepBuffer = outputBuffers[outputIndex];

            // recycle buffers first
            for (int i = 0; i < inputBuffers.Count; i++)
            {
                var buffer = inputBuffers[i];

                if (buffer != null && buffer != keepBuffer)
                    RecycleBuffer(inputBuffers[i]);

                inputBuffers[i] = null;
            }

            for (int i = 0; i < outputBuffers.Count; i++)
            {
                var buffer = outputBuffers[i];

                if (buffer != null && buffer != keepBuffer)
                    RecycleBuffer(outputBuffers[i]);

                outputBuffers[i] = null;
            }

            EnsureInputBufferCountForIndex(inputIndex);
            EnsureOutputBufferCountForIndex(outputIndex);

            sharedOutputBuffers.Clear();

            inputBuffers[inputIndex] = keepBuffer;
        }

        public void RecycleBuffers()
        {
            for(int i = 0; i < inputBuffers.Count; i++)
                if(inputBuffers[i] != null)
                    RecycleBuffer(inputBuffers[i]);

            for (int i = 0; i < outputBuffers.Count; i++)
                if(outputBuffers[i] != null)
                    RecycleBuffer(outputBuffers[i]);

            inputBuffers.Clear();
            outputBuffers.Clear();
            sharedOutputBuffers.Clear();
        }

        public void ClearOutputBuffer(int index)
        {
            if(sharedOutputBuffers.Count > index && sharedOutputBuffers[index] >= 0)
            {
                // must clear input buffer that this is shared from
                inputBuffers[sharedOutputBuffers[index]] = null;
                sharedOutputBuffers[index] = -1;
            }

            outputBuffers[index] = null;
        }

        public abstract void EnqueueTask(System.Action<C> task);

        public C CloneContext()
        {
            var clone = CloneSelf();

            // copy self
            clone.ExecutionContext = ExecutionContext;
            clone.ResultHandler = ResultHandler;

            return clone;
        }

        public virtual void RecycleContext()
        {
            RecycleBuffers();

            ExecutionContext = null;
            ResultHandler = null;
        }

        public abstract B CloneBuffer(B buffer);
        protected abstract void RecycleBuffer(B buffer);

        protected abstract C CloneSelf();

        void EnsureInputBufferCountForIndex(int index) => EnsureBufferCountForIndex(inputBuffers, index);
        void EnsureOutputBufferCountForIndex(int index) => EnsureBufferCountForIndex(outputBuffers, index);

        void EnsureBufferCountForIndex(List<B> list, int index)
        {
            while (list.Count > index)
                list.RemoveAt(list.Count - 1);

            while (list.Count <= index)
                list.Add(null);
        }
    }
}
