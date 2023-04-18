using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public interface INestedNode : INode
    {
        NodeGroup TargetGroup { get; }
        NodeRuntime TargetRuntime { get; }

        IOutput GetTargetExport(IOutput output);
        IOutput GetImportSource(IOutput import);
    }
}
