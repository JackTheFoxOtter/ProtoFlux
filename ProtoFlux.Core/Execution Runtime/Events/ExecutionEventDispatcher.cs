using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution
{
    public delegate void NodeEventHandler<in C>(C context, object eventData) where C : ExecutionContext;

    public class ExecutionEventDispatcher<C>
        where C : ExecutionContext
    {
        readonly struct Event : IEquatable<Event>, IComparable<Event>
        {
            public readonly NodeContextPath path;
            public readonly NodeEventHandler<C> handler;
            public readonly object eventData;

            public Event(NodeContextPath path, NodeEventHandler<C> handler, object eventData)
            {
                this.path = path;
                this.handler = handler;
                this.eventData = eventData;
            }

            public int CompareTo(Event other) => path.CompareTo(other.path);
            public bool Equals(Event other) => handler == other.handler && path.Equals(other.path) && ReferenceEquals(eventData, other.eventData);
        }

        public int ScheduledEventCount => ScheduledOrderedEventCount + ScheduledUnorderedEventCount;
        public int ScheduledOrderedEventCount => orderedEvents.Count;
        public int ScheduledUnorderedEventCount => unorderedEvents.Count;
        public bool IsEmpty => ScheduledEventCount == 0;

        public event Action FirstEventRegistered;

        List<Event> orderedEvents = new List<Event>();
        List<Event> unorderedEvents = new List<Event>();

        public void ScheduleEvent(NodeContextPath path, NodeEventHandler<C> handler, object eventData, bool ordered = true)
        {
            if (handler == null)
                throw new ArgumentNullException(nameof(handler));

            if (IsEmpty)
                FirstEventRegistered?.Invoke();

            (ordered ? orderedEvents : unorderedEvents).Add(new Event(path, handler, eventData));
        }

        public void ScheduleEvent(NodeContextPath path, Action<C> handler, bool ordered = true) => ScheduleEvent(path, (context, eventData) => handler(context), null, ordered);

        public void DispatchEvents(ExecutionRuntime<C> runtime, C context)
        {
            runtime.BeginStackFrame(context);
            context.PinFrame();

            NodeContextPath currentPath = new NodeContextPath();

            int orderedEventCount = orderedEvents.Count;
            int unorderedEventCount = unorderedEvents.Count;

            for (int i = 0; i < orderedEventCount; i++)
            {
                var e = orderedEvents[i];

                context.MoveToContext(currentPath, e.path);
                currentPath = e.path;

                e.handler(context, e.eventData);
            }

            // Unordered events can be sorted, which reduces the number of transitions between contexts
            unorderedEvents.Sort(0, unorderedEventCount, Comparer<Event>.Default);

            for(int i = 0; i < unorderedEventCount; i++)
            {
                var e = unorderedEvents[i];

                context.MoveToContext(currentPath, e.path);
                currentPath = e.path;

                e.handler(context, e.eventData);
            }

            // Exit back to root
            context.MoveToContext(currentPath, new NodeContextPath());

            context.UnpinFrame();
            runtime.EndStackFrame(context);

            orderedEvents.RemoveRange(0, orderedEventCount);
            unorderedEvents.RemoveRange(0, unorderedEventCount);

            // If new events were registered during the dispatching, then call the event again, to make sure that those events
            // are not lost. If system using this dispatcher depends on knowing when events are registered after dispatch, this would
            // effectively lead to the events being "stuck", because on the next event, the dispatcher won't be empty
            if (!IsEmpty)
                FirstEventRegistered?.Invoke();
        }

        public void ClearEvents()
        {
            orderedEvents.Clear();
            unorderedEvents.Clear();
        }
    }
}
