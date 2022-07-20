using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public abstract class CrossRuntimeInputAttribute : Attribute
    {
        public abstract bool IsValidTargetRuntime(NodeRuntime runtime);
    }
}
