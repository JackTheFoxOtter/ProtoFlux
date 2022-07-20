using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public enum SourceElement
    {
        NONE,
        Input,
        Output,
        Impulse,
        Action,
        Reference,
        ReferencingNode
    }

    public class NodeQueryContext
    {
        public bool WalkEvaluationInputs;
        public bool WalkImpulseTargets;
        public bool WalkReferences;
        public bool WalkEvaluatingNodes;
        public bool WalkImpulsingNodes;
        public bool WalkReferencingNodes;

        /// <summary>
        /// This will prevent the walking from immediatelly walking back along some connection.
        /// E.g. if walking goes from node A, which has input sourced from node B and then outputs
        /// of node B are walked, node A will be skipped, since that's where we just got to node B from.
        /// </summary>
        public bool SkipWalkingBack = true;

        /// <summary>
        /// Walk only impulses that are implicit (automatically executed), skipping any that are dynamically executed
        /// </summary>
        public bool OnlyImplicitImpulses;

        public NodeRuntime OnlyRuntime;
        public Predicate<INode> NodeFilter;

        public Dictionary<INode, bool> WalkedNodes;
        public HashSet<INode> LoopNodes;
        public NodeQueryAcceleration Acceleration;

        public bool RequiresAcceleration => WalkEvaluatingNodes || WalkImpulsingNodes || WalkReferencingNodes;
        public bool DetectedAnyLoops => LoopNodes?.Count > 0;

        public void EnsureAllocatedStructures(INode node)
        {
            if (WalkedNodes == null)
                WalkedNodes = new Dictionary<INode, bool>();

            if (Acceleration == null && RequiresAcceleration)
                Acceleration = new NodeQueryAcceleration(node.Runtime.Group);
        }

        public bool BeginWalkingNode(INode node)
        {
            if (WalkedNodes.TryGetValue(node, out var isWalking))
            {
                // the node is currently being walked, meaning that 
                if(isWalking)
                {
                    if (LoopNodes == null)
                        LoopNodes = new HashSet<INode>();

                    LoopNodes.Add(node);
                }

                return false;
            }
            else
            {
                WalkedNodes.Add(node, true);
                return true;
            }
        }

        public void FinishWalkingNode(INode node) => WalkedNodes[node] = false;

        public void SetWalkAll()
        {
            SetWalkAllEvaluation();
            SetWalkAllImpulses();
            SetWalkAllReferences();
        }

        public void SetWalkAllEvaluation()
        {
            WalkEvaluationInputs = true;
            WalkEvaluatingNodes = true;
        }

        public void SetWalkAllImpulses()
        {
            WalkImpulseTargets = true;
            WalkImpulsingNodes = true;
        }

        public void SetWalkAllReferences()
        {
            WalkReferences = true;
            WalkReferencingNodes = true;
        }
    }
}
