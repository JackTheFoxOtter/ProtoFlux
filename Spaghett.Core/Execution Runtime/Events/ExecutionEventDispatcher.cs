using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution
{
    public delegate void NodeEventHandler<in C>(C context, object eventData) where C : ExecutionContext;

    public class ExecutionEventDispatcher<C>
        where C : ExecutionContext
    {
        readonly struct Event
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
        }

        public int ScheduledEventCount => scheduledEvents.Count;

        List<Event> scheduledEvents = new List<Event>();

        public void ScheduleEvent(NodeContextPath path, NodeEventHandler<C> handler, object eventData) =>
            scheduledEvents.Add(new Event(path, handler, eventData));

        public void ScheduleEvent(NodeContextPath path, Action<C> handler) => ScheduleEvent(path, (context, eventData) => handler(context), null);

        public void DispatchEvents(ExecutionRuntime<C> runtime, C context)
        {
            runtime.BeginStackFrame(context);
            context.PinFrame();

            NodeContextPath currentPath = new NodeContextPath();

            foreach(var e in scheduledEvents)
            {
                context.MoveToContext(currentPath, e.path);
                currentPath = e.path;

                e.handler(context, e.eventData);
            }

            // Exit back to root
            context.MoveToContext(currentPath, new NodeContextPath());

            context.UnpinFrame();
            runtime.EndStackFrame(context);

            scheduledEvents.Clear();
        }

        public void ClearEvents() => scheduledEvents.Clear();
    }
}
