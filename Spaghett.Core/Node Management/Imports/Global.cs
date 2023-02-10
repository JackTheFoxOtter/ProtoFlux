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
    }
}
