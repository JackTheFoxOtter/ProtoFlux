using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    internal struct ChangeSourceInfo
    {
        public bool continuous;
        public List<ElementPath<IOutput>> outputs;

        public bool ProducesChanges => continuous || outputs?.Count > 0;

        public void SetContinuous()
        {
            outputs = null;
            continuous = true;
        }

        public void Add(IOutput output)
        {
            var allocatedList = true;
            Combine(new ElementPath<IOutput>(output), ref allocatedList);
        }

        public void Combine(ElementPath<IOutput> output, ref bool allocatedList)
        {
            if (continuous)
                throw new InvalidOperationException("Cannot add outputs when the changes are already continuous");

            if (outputs == null)
            {
                outputs = new List<ElementPath<IOutput>>();
                allocatedList = true;
            }
            else if (!allocatedList)
            {
                outputs = new List<ElementPath<IOutput>>(outputs);
                allocatedList = true;
            }

            outputs.Add(output);
        }

        public bool Combine(ChangeSourceInfo other, ref bool allocatedList)
        {
            if (other.continuous)
            {
                SetContinuous();
                return false; // nothing else matters anyomre, it's continuous
            }
            else if (other.outputs?.Count > 0)
            {
                if (outputs == null)
                    outputs = other.outputs;
                else
                {
                    if (!allocatedList)
                    {
                        outputs = new List<ElementPath<IOutput>>(outputs);
                        allocatedList = true;
                    }

                    outputs.AddRange(other.outputs);
                }
            }

            return true;
        }

        public override string ToString()
        {
            if (continuous)
                return "Continuous";
            else if (!ProducesChanges)
                return "No Changes";
            else
                return $"{outputs?.Count} outputs: {string.Join(", ", outputs)}";
        }
    }
}
