using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public static class EvaluationValidator
    {
        public static bool IsSourceValid(this INode node, int inputIndex, IOutput source)
        {
            // The data class must match
            if (node.GetInputTypeClass(inputIndex) != source.OutputDataClass)
                return false;

            if (node.Runtime != source.OwnerNode.Runtime)
            {
                var crossRuntime = node.GetInputCrossRuntime(inputIndex);

                if (crossRuntime == null)
                    return false;

                return crossRuntime.IsValidTargetRuntime(source.OwnerNode.Runtime);
            }

            return true;
        }

        public static bool CanEvaluate(this INode node, int inputIndex, IOutput source)
        {
            if (!node.IsSourceValid(inputIndex, source))
                return false;

            // evaluation cannot form any loops - those would be effectively infinite recursion
            // check if the node can be currently reached from the source by following input sources
            foreach(var evaluatingNode in source.OwnerNode.EnumerateNodes(new NodeQueryContext()
            {
                WalkEvaluationInputs = true,
                OnlyRuntime = node.Runtime
            }))
            {
                // the source is evaluating this node already, which means that this node cannot evaluate it
                if (evaluatingNode == node)
                    return false;
            }

            return true;
        }

        public static bool AreEvaluationConnectionsValid(this NodeGroup group)
        {
            foreach (var runtime in group.Runtimes)
                if (!runtime.AreEvaluationConnectionsValid())
                    return false;

            return true;
        }

        public static bool AreEvaluationConnectionsValid(this NodeRuntime runtime)
        {
            // Check if there are any invalid sources
            for(int i = 0; i < runtime.NodeCount; i++)
            {
                var node = runtime.GetNodeGeneric(i);

                for(int j = 0; j < node.InputCount; j++)
                {
                    var source = node.GetInputSource(j);

                    if (source != null && !node.IsSourceValid(j, source))
                        return false;
                }
            }

            var context = new NodeQueryContext();

            context.WalkEvaluationInputs = true;
            context.OnlyRuntime = runtime;

            // check all the nodes and make sure that there are no loops
            // using shared context prevents some branches from being walked multiple times
            for(int i = 0; i < runtime.NodeCount; i++)
            {
                var node = runtime.GetNodeGeneric(i);

                foreach (var evaluatingNode in node.EnumerateNodes(context))
                {
                    if (evaluatingNode == node || context.DetectedAnyLoops)
                        return false;
                }

                if (context.DetectedAnyLoops)
                    return false;
            }

            return true;
        }
    }
}
