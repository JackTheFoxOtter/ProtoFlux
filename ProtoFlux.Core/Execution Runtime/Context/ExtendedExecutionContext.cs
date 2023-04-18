using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution
{
    public abstract class ExtendedExecutionContext<C> : ExecutionContext
        where C : ExtendedExecutionContext<C>
    {
        public ExecutionUpdateDispatcher<C> Updates { get; set; }
        public ExecutionChangesDispatcher<C> Changes { get; set; }

        ExecutionEventDispatcher<C> _eventDispatcher;

        /// <summary>
        /// Gets the current event dispatcher. This is done as method with out parameter to prevent accessing the
        /// dispatcher using context.EventDispatcher in a closure, because this would capture context, which might be
        /// reused by the time the closure gets called. This way forces the nodes to capture the specific instance of
        /// event dispatcher at the time of the call.
        /// </summary>
        /// <param name="eventDispatcher"></param>
        public void GetEventDispatcher(out ExecutionEventDispatcher<C> eventDispatcher)
        {
            eventDispatcher = _eventDispatcher;
        }

        public int ScheduledEventCount => _eventDispatcher?.ScheduledEventCount ?? 0;
        public void DispatchEvents(ExecutionRuntime<C> runtime) => _eventDispatcher.DispatchEvents(runtime, (C)this);

        public void SetEventDispatcher(ExecutionEventDispatcher<C> eventDispatcher)
        {
            _eventDispatcher = eventDispatcher;
        }

        public ExtendedExecutionContext() : this(new SharedExecutionScope(), new ExecutionUpdateDispatcher<C>(), new ExecutionEventDispatcher<C>(), null)
        {

        }

        public ExtendedExecutionContext(SharedExecutionScope sharedExecutionScope,
            ExecutionUpdateDispatcher<C> updateDispatcher,
            ExecutionEventDispatcher<C> eventDispatcher,
            ExecutionChangesDispatcher<C> changesDispatcher) : base(sharedExecutionScope)
        {
            Updates = updateDispatcher;
            Changes = changesDispatcher;
            _eventDispatcher = eventDispatcher;
        }
    }

    public class ExtendedExecutionContext : ExtendedExecutionContext<ExtendedExecutionContext>
    {
    }
}
