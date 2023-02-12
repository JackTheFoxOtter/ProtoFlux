using Spaghett.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public abstract class Global
    {
        public NodeRuntime Runtime { get; private set; }
        public int Index { get; internal set; }
        public string Name { get; private set; }
        public abstract Type ValueType { get; }
        public abstract int ListenerCount { get; }
        internal abstract void AddMatchingTypeToList(GlobalRefList list);
        internal abstract void UpdateToInitialValue<C>(C context) where C : ExecutionContext;
        internal abstract void ResetValueToDefault<C>(C context) where C : ExecutionContext;

        public Global(NodeRuntime runtime, int index, string name)
        {
            Runtime = runtime;
            Index = index;
            Name = name;
        }
    }

    public class Global<T> : Global
    {
        public override Type ValueType => typeof(T);
        public override int ListenerCount => _listeners?.Count ?? 0;

        public Global(NodeRuntime runtime, int index, string name) : base(runtime, index, name)
        {
            
        }

        List<GlobalRef<T>> _listeners;

        internal void ValueChanged<C>(T oldValue, T newValue, C context)
            where C : ExecutionContext
        {
            if (context.IsEmpty)
                throw new InvalidOperationException("Cannot call ValueChanged with an empty context!");

            if (context.CurrentRuntime != Runtime)
                throw new InvalidOperationException("Cannot call ValueChanged with the context that's currently in a different runtime.");

            foreach(var listener in _listeners)
            {
                var executionNode = (IExecutionNode<C>)listener.OwnerNode;

                if (listener is ListGlobalRef<T> listRef)
                    executionNode.ListGlobalChanged<T>(listRef.List.Index, listRef.Index, oldValue, newValue, context);
                else
                    executionNode.GlobalChanged<T>(listener.Index, oldValue, newValue, context);
            }
        }

        internal override void UpdateToInitialValue<C>(C context) => ValueChanged<C>(default, context.CurrentScope.ReadGlobal<T>(Index), context);
        internal override void ResetValueToDefault<C>(C context) => ValueChanged<C>(context.CurrentScope.ReadGlobal<T>(Index), default, context);

        internal void RegisterListener(GlobalRef<T> listener)
        {
            if (_listeners == null)
                _listeners = new List<GlobalRef<T>>();

            _listeners.Add(listener);
        }

        internal void UnregisterListener(GlobalRef<T> listener)
        {
            if (!_listeners.Remove(listener))
                throw new InvalidOperationException("Given listener wasn't registered");
        }

        public override string ToString() => $"Global \"{Name}\" ({typeof(T).Name}). Listeners: {ListenerCount}";

        internal override void AddMatchingTypeToList(GlobalRefList list) => list.AddGlobalRef<T>();
    }
}
