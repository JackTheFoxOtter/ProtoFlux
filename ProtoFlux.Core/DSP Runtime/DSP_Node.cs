using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.DSP
{
    public abstract class DSP_Node<B, C> : Node, IDSP_Node<B, C>
        where B : DSP_Buffer
        where C : DSP_Context<B,C>
    {
        public virtual DSP_NodeMetadata DSP_Metadata => DSP_MetadataHelper.GetMetadata(GetType());

        public bool HasExecutionEntryPoints => DSP_Metadata.HasExecutionEntryPoints;

        public int InputBufferCount
        {
            get
            {
                var metadata = DSP_Metadata;

                if (metadata.DynamicBufferInputCount == 0)
                    return metadata.FixedBufferInputCount;

                var total = metadata.FixedBufferInputCount;

                for (int i = 0; i < metadata.DynamicBufferInputCount; i++)
                {
                    var index = BaseInputListIndex(i);
                    var list = GetInputList(index);

                    total += list.Count;
                }

                return total;
            }
        }

        public int OutputBufferCount
        {
            get
            {
                var metadata = DSP_Metadata;

                if (metadata.DynamicBufferOutputCount == 0)
                    return metadata.FixedBufferOutputCount;

                var total = metadata.FixedBufferOutputCount;

                for (int i = 0; i < metadata.DynamicBufferOutputCount; i++)
                {
                    var index = BaseOutputListIndex(i);
                    var list = GetOutputList(index);

                    total += list.Count;
                }

                return total;
            }
        }

        int BaseInputIndex(int index) => DSP_Metadata.FixedBufferInputs[index].Index;
        int BaseOutputIndex(int index) => DSP_Metadata.FixedBufferOutputs[index].Index;
        int BaseInputListIndex(int index) => DSP_Metadata.DynamicBufferInputs[index].Index;
        int BaseOutputListIndex(int index) => DSP_Metadata.DynamicBufferOutputs[index].Index;

        IInputList ConvertInputIndex(ref int index, out int listIndex)
        {
            if (index < FixedInputCount)
            {
                index = BaseInputIndex(index);
                listIndex = -1;
                return null;
            }

            index -= FixedInputCount;

            var metadata = DSP_Metadata;

            for(int i = 0; i < metadata.DynamicBufferInputCount; i++)
            {
                var list = GetInputList(BaseInputListIndex(i));

                if (index < list.Count)
                {
                    listIndex = i;
                    return list;
                }

                index -= list.Count;
            }

            throw new ArgumentOutOfRangeException(nameof(index));
        }

        IInputList GetOutputList(ref int index, out int listIndex)
        {
            if (index < FixedInputCount)
            {
                index = BaseOutputIndex(index);
                listIndex = -1;
                return null;
            }

            index -= FixedInputCount;

            var metadata = DSP_Metadata;

            for (int i = 0; i < metadata.DynamicBufferInputCount; i++)
            {
                var list = GetInputList(BaseInputListIndex(i));

                if (index < list.Count)
                {
                    listIndex = i;
                    return list;
                }

                index -= list.Count;
            }

            throw new ArgumentOutOfRangeException(nameof(index));
        }

        public abstract void Collect(DSP_BuildContext context, Span<bool> mask);

        public IOutput GetInputBufferSource(int index)
        {
            var list = ConvertInputIndex(ref index, out _);

            if (list == null)
                return GetInputSource(index);
            else
                return list.GetInputSource(index);
        }
        public bool IsInputBufferConditional(int index)
        {
            ConvertInputIndex(ref index, out int listIndex);

            if (listIndex < 0)
                return IsInputConditional(index);
            else
                return Metadata.DynamicInputs[listIndex].IsConditional;
        }

        public abstract void Process(C context);
    }
}
