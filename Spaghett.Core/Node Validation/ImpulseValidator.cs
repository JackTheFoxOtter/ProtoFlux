using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public static class ImpulseValidator
    {
        /// <summary>
        /// Validates if given target is a valid direct target of given impulse.
        /// This doesn't do any deeper checking, only checkes if the target can be directly referenced.
        /// If this function returns true, the target can still be invalid - for example by forming an infinite loop
        /// </summary>
        /// <param name="node"></param>
        /// <param name="impulseIndex"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public static bool IsValidTarget(this INode node, int impulseIndex, IOperation target)
        {
            // cross runtime impulses aren't supported right now
            // in case they're added in the future though, we can provide support for them here
            if (node.Runtime != target.OwnerNode.Runtime)
                return false;

            return true;
        }

        /// <summary>
        /// Checks if given target can be impulsed from given impulse of given node in the current node setup.
        /// This is to be used for any UI as a way to determine if a given connection can be made, before it's actually made.
        /// </summary>
        /// <param name="node">Node that owns the impulse</param>
        /// <param name="impulseIndex">Index of given impulse on the node</param>
        /// <param name="target">The target that this impulse would be set to.</param>
        /// <returns>Whether the given target can be impulse target</returns>
        public static bool CanImpulse(this INode node, int impulseIndex, ISyncOperation target)
        {
            if (!node.IsValidTarget(impulseIndex, target))
                return false;

            // If the impulse is a call, it can always impulse the target - those are dynamic
            if (node.GetImpulseType(impulseIndex) == ImpulseType.Call)
                return true;

            // continuations cannot form any loops - other impulses are ok (those will be dynamically checked and
            // broken during execution if they end up forming infinite loops
            foreach(var targetNode in target.OwnerNode.EnumerateNodes(new NodeQueryContext()
            {
                WalkImpulseTargets = true,
                OnlyDirectFlows = true,
                OnlyRuntime = node.Runtime
            }))
            {
                // we reached the source node from the target by following only continuations
                // meaning we'd end up forming an infinite sequence
                if (targetNode == node)
                    return false;
            }

            return true;
        }

        public static bool AreImpulseConnectionsValid(this NodeGroup group)
        {
            foreach (var runtime in group.Runtimes)
                if (!runtime.AreImpulseConnectionsValid())
                    return false;

            return true;
        }

        public static bool AreImpulseConnectionsValid(this NodeRuntime runtime)
        {
            // Check if there are any invalid sources
            for (int i = 0; i < runtime.NodeCount; i++)
            {
                var node = runtime.GetNodeGeneric(i);

                for (int j = 0; j < node.ImpulseCount; j++)
                {
                    var target = node.GetImpulseTarget(j);

                    if (target != null && !node.IsValidTarget(j, target))
                        return false;
                }
            }

            var context = new NodeQueryContext();

            context.WalkImpulseTargets = true;
            context.OnlyDirectFlows = true;
            context.OnlyRuntime = runtime;

            // follow all the implicit impulses and make sure there are no loops
            for(int i = 0; i < runtime.NodeCount; i++)
            {
                var node = runtime.GetNodeGeneric(i);

                foreach(var targetNode in node.EnumerateNodes(context))
                {
                    if (targetNode == node || context.DetectedAnyLoops)
                        return false;
                }

                if (context.DetectedAnyLoops)
                    return false;
            }

            return true;
        }
    }
}
