using Spaghett.Runtimes.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core.TestNodes
{
    public interface ITestEventSource<T>
    {
        event Action<T> OnEvent;
    }

    public class TestEventSource<T> : ITestEventSource<T>
    {
        public event Action<T> OnEvent;

        public void TriggerEvent(T arg) => OnEvent?.Invoke(arg);
    }

    public class TestEventDispatchNode<T> : VoidNode<ExecutionContext>
    {
        public override bool CanBeEvaluated => false;

        public ExecutionEventDispatcher<ExecutionContext> Dispatcher;

        public readonly GlobalRef<ITestEventSource<T>> EventSource;

        public Call OnEvent;
        public readonly ObjectOutput<T> EventArg;

        ObjectStore<ITestEventSource<T>> _registeredSource;
        ObjectStore<Action<T>> _registeredEvent;

        void OnEventSourceChanged(ITestEventSource<T> eventSource, ExecutionContext context)
        {
            var prevSource = _registeredSource.Read(context);
            var prevEvent = _registeredEvent.Read(context);

            if (prevSource != null)
                prevSource.OnEvent -= _registeredEvent.Read(context);

            if(eventSource != null)
            {
                var path = context.CaptureContextPath();

                Action<T> newEvent = (v) => Dispatcher.ScheduleEvent(path, HandleEvent, v);

                eventSource.OnEvent += newEvent;

                _registeredEvent.Write(newEvent, context);
                _registeredSource.Write(eventSource, context);
            }
            else
            {
                _registeredEvent.Clear(context);
                _registeredSource.Clear(context);
            }
        }

        void HandleEvent(ExecutionContext context, object eventData)
        {
            var arg = (T)eventData;

            EventArg.Write(arg, context);
            OnEvent.Execute(context);
        }
    }
}
