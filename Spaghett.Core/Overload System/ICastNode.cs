using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public interface ICast : INode
    {
        bool IsImplicit { get; }
        Type InputType { get; }
        Type OutputType { get; }
    }
}
