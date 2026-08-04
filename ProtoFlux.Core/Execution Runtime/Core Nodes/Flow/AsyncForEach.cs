using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.Execution.Nodes
{
    [NodeCategory("Flow/Async")]
    [NodeName("Async ForEach")]
    public abstract class AsyncForEach<TCollection, TElement> : AsyncActionNode<ExecutionContext>
        where TCollection : IEnumerable<TElement>
    {
        public override bool CanBeEvaluated => false;

        public ObjectInput<TCollection> Collection;
        public ValueInput<bool> Reverse;

        public AsyncCall LoopStart;
        public AsyncCall LoopIteration;

        public Continuation LoopFailed;
        public Continuation LoopEnd;

        protected override async Task<IOperation> RunAsync(ExecutionContext context)
        {
            var _collection = Collection.Evaluate(context) as IEnumerable<TElement>;
            var _reverse = Reverse.Evaluate(context);

            await LoopStart.ExecuteAsync(context);

            bool failed = false;

            if (_collection != null)
            {
                if (_reverse)
                    _collection = _collection.Reverse();

                try
                {
                    foreach (var element in _collection)
                    {
                        if (context.AbortExecution)
                            throw new ExecutionAbortedException(Runtime as IExecutionRuntime, this, LoopIteration.Target, true,
                                $"Foreach Collection: {_collection}, Reverse: {_reverse}");

                        WriteElement(element, context);
                        await LoopIteration.ExecuteAsync(context);
                    }
                }
                catch (InvalidOperationException invalidOperationEx)
                {
                    // TODO!!! Is this going to be same on different locales?
                    if (invalidOperationEx.Message.Contains("Collection was modified"))
                        failed = true;
                    else
                        throw;
                }

                WriteElement(default, context);
            }

            return failed ? LoopFailed.Target : LoopEnd.Target;
        }

        protected abstract void WriteElement(TElement element, ExecutionContext context);
    }

    [NodeOverload("Core.AsyncForEach")]
    public class AsyncForEachValue<TCollection, TElement> : AsyncForEach<TCollection, TElement>
        where TElement : unmanaged
        where TCollection : IEnumerable<TElement>
    {
        public readonly ValueOutput<TElement> Element;

        protected override void WriteElement(TElement element, ExecutionContext context) => Element.Write(element, context);
    }

    [NodeOverload("Core.AsyncForEach")]
    public class AsyncForEachObject<TCollection, TElement> : AsyncForEach<TCollection, TElement>
        where TElement : unmanaged
        where TCollection : IEnumerable<TElement>
    {
        public readonly ObjectOutput<TElement> Element;

        protected override void WriteElement(TElement element, ExecutionContext context) => Element.Write(element, context);
    }
}
