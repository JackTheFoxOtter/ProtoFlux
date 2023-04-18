using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.DSP
{
    public interface IDSP_Node : INode
    {
        DSP_NodeMetadata DSP_Metadata { get; }
        bool HasExecutionEntryPoints { get; }
        int InputBufferCount { get; }
        int OutputBufferCount { get; }

        IOutput GetInputBufferSource(int index);
        bool IsInputBufferConditional(int index);

        void Collect(DSP_BuildContext context, Span<bool> mask);
    }

    public interface IDSP_Node<B,C> : IDSP_Node
        where B : DSP_Buffer
        where C : DSP_Context<B,C>
    {
        void Process(C context);
    }
}
