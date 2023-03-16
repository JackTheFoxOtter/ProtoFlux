using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public static class NodeQueryHelper
    {
        public static IEnumerable<INode> EnumerateNodes(this INode node, NodeQueryContext context,
            INode sourceNode = null, SourceElement sourceElement = SourceElement.NONE)
        {
            if (context.OnlyRuntime != null && node.Runtime != context.OnlyRuntime)
                yield break;

            if (context.NodeFilter != null && !context.NodeFilter(node))
                yield break;

            context.EnsureAllocatedStructures(node);

            if (!context.BeginWalkingNode(node))
                yield break;

            // skip yielding self if this is the origin node
            if (sourceNode != null)
                yield return node;

            if (context.WalkEvaluationInputs)
            {
                for (int i = 0; i < node.InputCount; i++)
                {
                    var source = node.GetInputSource(i);

                    if (source == null)
                        continue;

                    // Don't walk back on the same element that this node got walked from
                    if (context.SkipWalkingBack && source.OwnerNode == sourceNode && sourceElement == SourceElement.Output)
                        continue;

                    foreach (var nestedNode in source.OwnerNode.EnumerateNodes(context, node, SourceElement.Input))
                        yield return nestedNode;
                }
            }

            if(context.WalkImpulseTargets)
            {
                if (!context.OnlyDirectFlows || node.HasSingleContinuation)
                {
                    for (int i = 0; i < node.ImpulseCount; i++)
                    {
                        var target = node.GetImpulseTarget(i);

                        if (target == null)
                            continue;

                        if (context.SkipWalkingBack && target.OwnerNode == sourceNode && sourceElement == SourceElement.Action)
                            continue;

                        foreach (var nestedNode in target.OwnerNode.EnumerateNodes(context, node, SourceElement.Impulse))
                            yield return nestedNode;
                    }
                }
            }

            if(context.WalkReferences)
            {
                for (int i = 0; i < node.FixedReferenceCount; i++)
                {
                    var target = node.GetReferenceTarget(i);

                    if (target == null)
                        continue;

                    if (context.SkipWalkingBack && target == sourceNode && sourceElement == SourceElement.ReferencingNode)
                        continue;

                    foreach (var nestedNode in target.EnumerateNodes(context, node, SourceElement.Reference))
                        yield return nestedNode;
                }
            }

            if(context.WalkEvaluatingNodes)
            {
                foreach(var evaluatingNode in context.Acceleration.GetEvaluatingNodes(node))
                {
                    if (context.SkipWalkingBack && evaluatingNode == sourceNode && sourceElement == SourceElement.Input)
                        continue;

                    foreach (var nestedNode in evaluatingNode.EnumerateNodes(context, node, SourceElement.Output))
                        yield return nestedNode;
                }
            }

            if(context.WalkImpulsingNodes)
            {
                foreach(var impulsingNode in context.Acceleration.GetImpulsingNodes(node))
                {
                    if (context.SkipWalkingBack && impulsingNode == sourceNode && sourceElement == SourceElement.Impulse)
                        continue;

                    foreach (var nestedNode in impulsingNode.EnumerateNodes(context, node, SourceElement.Action))
                        yield return nestedNode;
                }
            }

            if(context.WalkReferencingNodes)
            {
                foreach(var referencingNode in context.Acceleration.GetReferencingNodes(node))
                {
                    if (context.SkipWalkingBack && referencingNode == sourceNode && sourceElement == SourceElement.Reference)
                        continue;

                    foreach (var nestedNode in referencingNode.EnumerateNodes(context, node, SourceElement.ReferencingNode))
                        yield return nestedNode;
                }
            }

            context.FinishWalkingNode(node);
        }
    }
}
