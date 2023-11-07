using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace ProtoFlux.Core
{
    public enum OutputChangeSource
    {
        // the output itself is not source of any changes, they only pass through
        Passthrough,
        // the output can produce individual changes, that are explicit and likely irregular
        Individual,
        // the output produces continuous changes - it will change every time it's evaluated
        Continuous
    }

    public abstract class OutputMetadataBase : IElementMetadata
    {
        public int Index { get; private set; }
        public string Name { get; private set; }
        public FieldInfo Field { get; private set; }
        public OutputChangeSource ChangeType { get; private set; }

        public OutputMetadataBase(int index, Type ownerType, FieldInfo field)
        {
            Index = index;
            Name = field?.Name ?? "*";
            Field = field;

            ChangeType = OutputChangeSource.Passthrough;

            if (field != null)
            {
                if (field.GetCustomAttribute<ContinuouslyChangingAttribute>() != null)
                    ChangeType = OutputChangeSource.Continuous;
                else if (field.GetCustomAttribute<ChangeSourceAttribute>() != null)
                    ChangeType = OutputChangeSource.Individual;
            }
            else
            {
                // It's an implicit output
                if (ownerType.GetCustomAttribute<ContinuouslyChangingAttribute>() != null)
                    ChangeType = OutputChangeSource.Continuous;
                else if (ownerType.GetCustomAttribute<ChangeSourceAttribute>() != null)
                    ChangeType = OutputChangeSource.Individual;
            }
        }
    }
}
