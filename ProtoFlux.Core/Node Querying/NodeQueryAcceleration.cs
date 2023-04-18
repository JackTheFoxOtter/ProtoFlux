using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public class NodeQueryAcceleration
    {
        public NodeGroup Group { get; private set; }

        Dictionary<INode, HashSet<INode>> evaluatingNodes = new Dictionary<INode, HashSet<INode>>();
        Dictionary<INode, HashSet<INode>> impulsingNodes = new Dictionary<INode, HashSet<INode>>();
        Dictionary<INode, HashSet<INode>> referencingNodes = new Dictionary<INode, HashSet<INode>>();

        public NodeQueryAcceleration(NodeGroup group)
        {
            this.Group = group;

            Build();
        }

        void Build()
        {
            foreach(var runtime in Group.Runtimes)
                for(int n = 0; n < runtime.NodeCount; n++)
                {
                    var node = runtime.GetNodeGeneric(n);

                    for(int i = 0; i < node.InputCount; i++)
                    {
                        var source = node.GetInputSource(i);

                        if(source?.OwnerNode != null)
                        {
                            if(!evaluatingNodes.TryGetValue(source.OwnerNode, out var list))
                            {
                                list = new HashSet<INode>();
                                evaluatingNodes.Add(source.OwnerNode, list);
                            }

                            list.Add(node);
                        }
                    }

                    for(int i = 0; i < node.ImpulseCount; i++)
                    {
                        var target = node.GetImpulseTarget(i);

                        if(target?.OwnerNode != null)
                        {
                            if(!impulsingNodes.TryGetValue(target.OwnerNode, out var list))
                            {
                                list = new HashSet<INode>();
                                impulsingNodes.Add(target.OwnerNode, list);
                            }

                            list.Add(node);
                        }
                    }

                    for (int i = 0; i < node.FixedReferenceCount; i++)
                    {
                        var target = node.GetReferenceTarget(i);

                        if(target != null)
                        {
                            if(!referencingNodes.TryGetValue(target, out var list))
                            {
                                list = new HashSet<INode>();
                                referencingNodes.Add(target, list);
                            }

                            list.Add(node);
                        }
                    }
                }
        }

        public IEnumerable<INode> GetEvaluatingNodes(INode node)
        {
            if (evaluatingNodes.TryGetValue(node, out var list))
                return list;

            return Enumerable.Empty<INode>();
        }

        public IEnumerable<INode> GetImpulsingNodes(INode node)
        {
            if (impulsingNodes.TryGetValue(node, out var list))
                return list;

            return Enumerable.Empty<INode>();
        }

        public IEnumerable<INode> GetReferencingNodes(INode node)
        {
            if (referencingNodes.TryGetValue(node, out var list))
                return list;

            return Enumerable.Empty<INode>();
        }
    }
}
