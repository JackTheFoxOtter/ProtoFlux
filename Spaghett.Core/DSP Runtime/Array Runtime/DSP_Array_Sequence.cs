using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Runtimes.DSP.Array
{
    public class DSP_Array_Sequence : DSP_Sequence<IDSP_Array_Node, DSP_Array_Sequence, DSP_Array_Context, DSP_Array_Buffer, DSP_Array_Action>
    {
        protected override DSP_Array_Action CreateAction(IDSP_Node node)
        {
            return new DSP_Array_Action((IDSP_Array_Node)node);
        }
    }
}
