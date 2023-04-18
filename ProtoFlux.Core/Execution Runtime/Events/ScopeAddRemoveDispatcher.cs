using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution
{
    public class ScopeAddRemoveDispatcher<C>
        where C : ExecutionContext
    {
        Dictionary<NodeContextPath, Dictionary<IScopeEventListener<C>, ScopeNode>> registeredNodes = new Dictionary<NodeContextPath, Dictionary<IScopeEventListener<C>, ScopeNode>>();

        bool _hasNewNodes;

        class ScopeNode
        {
            public readonly IScopeEventListener<C> Node;
            public bool NewlyAdded;
            public bool Exists;

            public ScopeNode(IScopeEventListener<C> node)
            {
                this.Node = node;
            }
        }

        public void UpdateScopesAndSendRemoved(ExecutionRuntime<C> runtime, C context) =>
            UpdateScopesAndSendRemoved(runtime, context, true);

        void UpdateScopesAndSendRemoved(ExecutionRuntime<C> runtime, C context, bool scanForNewNodes)
        {
            if (!context.TryEnterRuntimeOnce(runtime))
                throw new InvalidOperationException("Target runtime can be entered only once, but it has already been entered in this context");

            runtime.BeginStackFrame(context);
            context.PinFrame();

            // Mark all nodes as not existing, so we can then remove them later if we don't end up encountering them
            foreach (var group in registeredNodes)
                foreach (var node in group.Value)
                    node.Value.Exists = false;

            // Process the scopes recursively
            if(scanForNewNodes)
                ProcessScope(runtime, context);

            var currentPath = new NodeContextPath();

            // Go through all and send events to any that were removed from the scope
            List<NodeContextPath> pathsToRemove = null;

            foreach (var group in registeredNodes)
            {
                List<IScopeEventListener<C>> toRemove = null;

                foreach (var node in group.Value)
                {
                    if (!node.Value.Exists)
                    {
                        // make sure we are in the right context first
                        context.MoveToContext(currentPath, group.Key);
                        currentPath = group.Key;

                        // Never send removed event to nodes that are NewlyAdded - those have not received the added event yet
                        // for some reason, so they should not receive the removal event either
                        if(!node.Value.NewlyAdded)
                            node.Value.Node.RemovedFromScope(context);

                        if (toRemove == null)
                            toRemove = new List<IScopeEventListener<C>>();

                        toRemove.Add(node.Key);
                    }
                }

                if (toRemove != null)
                {
                    foreach (var remove in toRemove)
                        group.Value.Remove(remove);

                    if(group.Value.Count == 0)
                    {
                        if (pathsToRemove == null)
                            pathsToRemove = new List<NodeContextPath>();

                        pathsToRemove.Add(group.Key);
                    }
                }
            }

            if (pathsToRemove != null)
                foreach (var path in pathsToRemove)
                    registeredNodes.Remove(path);

            // move back to root runtime
            context.MoveToContext(currentPath, new NodeContextPath());

            context.UnpinFrame();
            runtime.EndStackFrame(context);

            context.ExitRuntimeOnce(runtime);
        }

        public void SendAllRemovedEvents(ExecutionRuntime<C> runtime, C context) =>
            UpdateScopesAndSendRemoved(runtime, context, false);

        public void SendAddedEvents(ExecutionRuntime<C> runtime, C context)
        {
            if (!_hasNewNodes)
                return;

            if (!context.TryEnterRuntimeOnce(runtime))
                throw new InvalidOperationException("Target runtime can be entered only once, but it has already been entered in this context");

            runtime.BeginStackFrame(context);
            context.PinFrame();

            var currentPath = new NodeContextPath();

            foreach (var group in registeredNodes)
            {
                foreach(var node in group.Value)
                {
                    if(node.Value.NewlyAdded)
                    {
                        context.MoveToContext(currentPath, group.Key);
                        currentPath = group.Key;

                        node.Value.Node.AddedToScope(context);

                        node.Value.NewlyAdded = false;
                    }
                }
            }

            _hasNewNodes = false;

            context.MoveToContext(currentPath, new NodeContextPath());

            context.UnpinFrame();
            runtime.EndStackFrame(context);

            context.ExitRuntimeOnce(runtime);
        }

        void ProcessScope(ExecutionRuntime<C> runtime, C context)
        {
            var path = context.CaptureContextPath();

            Dictionary<IScopeEventListener<C>, ScopeNode> dict = null;

            foreach (var node in runtime.Nodes)
            {
                switch (node)
                {
                    case IScopeEventListener<C> listener:
                        if (dict == null)
                            dict = EnsureScopeDictionary(path);

                        if (dict.TryGetValue(listener, out var scopeNode))
                            scopeNode.Exists = true;
                        else
                        {
                            scopeNode = new ScopeNode(listener);
                            scopeNode.NewlyAdded = true;
                            scopeNode.Exists = true;

                            _hasNewNodes = true;

                            dict.Add(listener, scopeNode);
                        }

                        break;

                    case NestedNode<C> nested:
                        // nest into the target scope and run recursively
                        if(context.TryEnterRuntimeOnce(nested.Target))
                        {
                            nested.EnterTargetFrame(context);

                            ProcessScope(nested.Target, context);

                            nested.ExitTargetFrame(context);

                            context.ExitRuntimeOnce(nested.Target);
                        }
                        break;
                }
            }
        }

        Dictionary<IScopeEventListener<C>, ScopeNode> EnsureScopeDictionary(NodeContextPath path)
        {
            if (registeredNodes.TryGetValue(path, out var dict))
                return dict;

            dict = new Dictionary<IScopeEventListener<C>, ScopeNode>();

            registeredNodes.Add(path, dict);

            return dict;
        }
    }
}
