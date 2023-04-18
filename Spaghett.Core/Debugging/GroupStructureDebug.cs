using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ProtoFlux.Core
{
    public partial class NodeGroup
    {
        public string PrintDebugStructure()
        {
            var str = new StringBuilder();

            str.AppendLine(Name);

            foreach (var runtime in runtimes)
                PrintRuntime(str, runtime, 1);

            return str.ToString();
        }

        void PrintRuntime(StringBuilder str, NodeRuntime runtime, int indent)
        {
            Indent(str, indent);

            str.AppendLine($"{runtime.GetType().GetNiceTypeName()} ({runtime.NodeCount} nodes)");

            for (int i = 0; i < runtime.NodeCount; i++)
                PrintNode(str, runtime.GetNodeGeneric(i), indent + 1);
        }

        void PrintNode(StringBuilder str, INode node, int indent)
        {
            Indent(str, indent);

            str.AppendLine($"[{node.IndexInGroup}] {node.GetType().GetNiceTypeName()}");

            if (node.FixedInputCount > 0)
            {
                Indent(str, indent + 1);
                str.AppendLine("Inputs:");

                for (int i = 0; i < node.FixedInputCount; i++)
                {
                    var source = node.GetInputSource(i);

                    if (source == null)
                        continue;

                    Indent(str, indent + 2);

                    str.AppendLine($"{node.GetInputName(i)}: {PrintInputSource(source)}");
                }
            }

            if (node.DynamicInputCount > 0)
            {
                Indent(str, indent + 1);
                str.AppendLine("Dynamic Inputs:");

                for (int i = 0; i < node.DynamicInputCount; i++)
                {
                    var list = node.GetInputList(i);

                    Indent(str, indent + 2);

                    str.AppendLine($"{node.GetInputListName(i)} (Count: {list.Count})");

                    for (int n = 0; n < list.Count; n++)
                    {
                        Indent(str, indent + 3);

                        var source = list.GetInputSource(n);

                        str.AppendLine($"{n}: {PrintInputSource(source)}");
                    }
                }
            }

            if (node.FixedImpulseCount > 0)
            {
                Indent(str, indent + 1);
                str.AppendLine("Impulses:");

                for (int i = 0; i < node.FixedImpulseCount; i++)
                {
                    var target = node.GetImpulseTarget(i);

                    if (target == null)
                        continue;

                    Indent(str, indent + 2);

                    str.AppendLine($"{node.GetImpulseName(i)}: {PrintImpulseTarget(target)}");
                }
            }

            if (node.DynamicImpulseCount > 0)
            {
                Indent(str, indent + 1);
                str.AppendLine("Dynamic Impulses:");

                for (int i = 0; i < node.DynamicImpulseCount; i++)
                {
                    var list = node.GetImpulseList(i);

                    Indent(str, indent + 2);

                    str.AppendLine($"{node.GetImpulseListName(i)} (Count: {list.Count})");

                    for (int n = 0; n < list.Count; n++)
                    {
                        Indent(str, indent + 3);

                        var source = list.GetImpulseTarget(n);

                        str.AppendLine($"{n}: {PrintImpulseTarget(source)}");
                    }
                }
            }
        }

        string PrintInputSource(IOutput source)
        {
            if (source == null)
                return "(none)";

            source.FindOutputIndex(out var index, out var listIndex);

            string outputInfo;

            if (listIndex >= 0)
                outputInfo = $"{source.OwnerNode.GetOutputListName(listIndex)}[{index}]";
            else
                outputInfo = $"{source.OwnerNode.GetOutputName(index)}";

            return $"{outputInfo} on [{source.OwnerNode.IndexInGroup}] {source.OwnerNode.GetType().GetNiceTypeName()} (Type: {source.OutputType} - {source.OutputDataClass})";
        }

        string PrintImpulseTarget(IOperation target)
        {
            if (target == null)
                return "(none)";

            target.FindOperationIndex(out var index, out var listIndex);

            string actionInfo;

            if (listIndex >= 0)
                actionInfo = $"{target.OwnerNode.GetOperationList(listIndex)}[{index}]";
            else
                actionInfo = $"{target.OwnerNode.GetOperation(index)}";

            return $"{actionInfo} on [{target.OwnerNode.IndexInGroup}] {target.OwnerNode.GetType().GetNiceTypeName()}";
        }

        void Indent(StringBuilder str, int indent)
        {
            for (int i = 0; i < indent; i++)
                str.Append("-");
        }
    }
}
