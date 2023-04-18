using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public static class NodeHelper
    {
        public static int FindLinearOutputIndex(this IOutput output)
        {
            output.FindOutputIndex(out int index, out int listIndex);

            if (listIndex < 0)
                return index;

            for (int i = 0; i < listIndex; i++)
                index += output.OwnerNode.GetOutputList(i).Count;

            return index;
        }

        public static void FindOutputIndex(this IOutput output, out int index, out int listIndex)
        {
            var node = output.OwnerNode;

            for (int i = 0; i < node.FixedOutputCount; i++)
            {
                if (node.GetOutput(i) == output)
                {
                    index = i;
                    listIndex = -1;
                    return;
                }
            }

            // list
            var listOutput = (IListOutput)(output);

            for(int i = 0; i < node.DynamicOutputCount; i++)
            {
                if(node.GetOutputList(i) == listOutput.List)
                {
                    index = listOutput.Index;
                    listIndex = i;
                    return;
                }
            }

            throw new NotImplementedException("Unsuported output type: " + output);
        }

        public static void FindOperationIndex(this IOperation operation, out int index, out int listIndex)
        {
            var node = operation.OwnerNode;            

            for(int i = 0; i < node.FixedOperationCount; i++)
            {
                if(node.GetOperation(i) == operation)
                {
                    index = i;
                    listIndex = -1;
                    return;
                }    
            }

            // list
            var listOperation = (IListOperation)operation;

            for(int i = 0; i < node.DynamicOperationCount; i++)
            {
                if(node.GetOperationList(i) == listOperation.List)
                {
                    index = listOperation.Index;
                    listIndex = i;
                    return;
                }
            }

            throw new NotImplementedException("Unsupported action type: " + operation);
        }

        public static int FindLinearOperationIndex(this IOperation operation)
        {
            operation.FindOperationIndex(out int index, out int listIndex);

            if (listIndex < 0)
                return index;

            for (int i = 0; i < listIndex; i++)
                index += operation.OwnerNode.GetOperationList(i).Count;

            return index;
        }

        public static IOutput RemapOutput(this IOutput output, Dictionary<INode, INode> remappedNodes = null)
        {
            if (output == null)
                return null;

            if(remappedNodes != null && output.OwnerNode != null 
                && remappedNodes.TryGetValue(output.OwnerNode, out var replacement))
            {
                // the source node has been replaced, must also replace the input source
                output.FindOutputIndex(out var index, out var listIndex);

                var replacementMetadata = replacement.Metadata;
                var ownerMetadata = output.OwnerNode.Metadata;

                if (listIndex < 0)
                {
                    var replacementOutput = replacementMetadata.GetOutputByName(ownerMetadata.FixedOutputs[index].Name);

                    if (replacementOutput == null)
                        return null;
                    else
                        return replacement.GetOutput(replacementOutput.Index);
                }
                else
                {
                    var replacementList = replacementMetadata.GetOutputListByName(ownerMetadata.DynamicOutputs[listIndex].Name);

                    if (replacementList == null)
                        return null;

                    var list = replacement.GetOutputList(replacementList.Index);

                    if (index >= list.Count)
                        return null;

                    return list.GetOutput(index);
                }
            }

            return output;
        }

        public static IOperation RemapTarget(this IOperation target, Dictionary<INode, INode> remappedNodes = null)
        {
            if(remappedNodes != null && target.OwnerNode != null 
                && remappedNodes.TryGetValue(target.OwnerNode, out var replacement))
            {
                target.FindOperationIndex(out var index, out var listIndex);

                var replacementMetadata = replacement.Metadata;
                var ownerMetadata = target.OwnerNode.Metadata;

                if(listIndex < 0)
                {
                    var replacementAction = replacementMetadata.GetOperationByName(ownerMetadata.FixedOperations[index].Name);

                    if (replacementAction == null)
                        return null;
                    else
                        return replacement.GetOperation(replacementAction.Index);
                }
                else
                {
                    var replacementList = replacementMetadata.GetOperationByName(ownerMetadata.DynamicOutputs[listIndex].Name);

                    if (replacementList == null)
                        return null;

                    var list = replacement.GetOperationList(replacementList.Index);

                    if (index >= list.Count)
                        return null;

                    return list.GetOperation(index);
                }
            }

            return target;
        }
    }
}
