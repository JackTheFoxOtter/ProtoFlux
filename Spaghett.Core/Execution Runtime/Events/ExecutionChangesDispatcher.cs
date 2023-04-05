using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution
{
    public class ExecutionChangesDispatcher<C>
        where C : ExecutionContext
    {
        NodeGroup group;

        public int CurrentChangedCount => changedNodes.Count;
        public IEnumerable<ElementPath<INode>> CurrentChangedNodes => changedNodes;

        SortedSet<ElementPath<INode>> changedNodes = new SortedSet<ElementPath<INode>>();
        SortedSet<ElementPath<INode>> backBuffer = new SortedSet<ElementPath<INode>>();

        public ExecutionChangesDispatcher(NodeGroup group)
        {
            this.group = group;
        }

        public void AllTrackedChanged() => group.AllChanged(changedNodes);

        public void MarkChanged(INode node) => changedNodes.Add(new ElementPath<INode>(node));
        public void MarkChanged(INode node, NodeContextPath path) => changedNodes.Add(new ElementPath<INode>(node, path));

        public void OutputChanged(ElementPath<IOutput> node)
        {
            group.OutputChanged(node, changedNodes);
        }

        public void ClearChanges()
        {
            changedNodes.Clear();
        }

        public int DispatchChangeToAllListeners(ExecutionRuntime<C> runtime, C context)
        {
            if (!context.TryEnterRuntimeOnce(runtime))
                throw new InvalidOperationException("Target runtime has already been entered");

            runtime.BeginStackFrame(context);
            context.PinFrame();

            var count = DispatchChangeToAllRecursively(runtime, context);

            context.UnpinFrame();
            runtime.EndStackFrame(context);

            context.ExitRuntimeOnce(runtime);

            return count;
        }

        int DispatchChangeToAllRecursively(ExecutionRuntime<C> runtime, C context)
        {
            int count = 0;

            foreach (var node in runtime.Nodes)
            {
                if (node is IExecutionChangeListener<C> listener)
                {
                    listener.Changed(context);
                    count++;
                }
            }

            foreach (var nestedNode in runtime.GetNestedNodes(true))
            {
                var nested = (NestedNode<C>)nestedNode;

                if (!context.TryEnterRuntimeOnce(nested.Target))
                    continue;

                nested.EnterTargetFrame(context);
                context.PinFrame();

                count += DispatchChangeToAllRecursively(nested.Target, context);

                context.UnpinFrame();
                nested.ExitTargetFrame(context);

                context.ExitRuntimeOnce(nested.Target);
            }

            return count;
        }

        public int DispatchChanges(ExecutionRuntime<C> runtime, C context)
        {
            (backBuffer, changedNodes) = (changedNodes, backBuffer);

            runtime.BeginStackFrame(context);
            context.PinFrame();

            NodeContextPath currentPath = new NodeContextPath();

            // run any continuous changes first
            foreach(var element in group.ContinuousChanges)
            {
                var node = element.element;

                if(node is IExecutionChangeListener<C> listener)
                {
                    context.MoveToContext(currentPath, element.path);
                    currentPath = element.path;

                    listener.Changed(context);
                }
            }

            // dispatch any changed nodes
            foreach(var element in backBuffer)
            {
                var node = element.element;

                if(node is IExecutionChangeListener<C> listener)
                {
                    context.MoveToContext(currentPath, element.path);
                    currentPath = element.path;

                    listener.Changed(context);
                }
            }

            var count = backBuffer.Count;

            backBuffer.Clear();

            // Exit back to root
            context.MoveToContext(currentPath, new NodeContextPath());

            context.UnpinFrame();
            runtime.EndStackFrame(context);

            return count;
        }
    }
}
