using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using ProtoFlux.Core;

namespace ProtoFlux.Runtimes.DSP
{
    public abstract class DSP_Sequence<TNode, TSequence, TContext, TBuffer, TAction>
        where TNode : class, IDSP_Node<TBuffer, TContext>
        where TSequence : DSP_Sequence<TNode, TSequence, TContext, TBuffer, TAction>
        where TContext : DSP_Context<TBuffer,TContext>
        where TBuffer : DSP_Buffer
        where TAction : DSP_Action<TNode, TSequence, TContext, TBuffer, TAction>
    {
        List<TAction> _actions = new List<TAction>();
        List<TBuffer> _dependencyBuffers = new List<TBuffer>();
        int _missingDependencies = 0;

        public TNode LastNode
        {
            get
            {
                if (_actions.Count == 0)
                    return null;

                return _actions[_actions.Count - 1].Node;
            }
        }

        internal void AllocateDependency(int inputIndex)
        {
            while(_dependencyBuffers.Count <= inputIndex)
                _dependencyBuffers.Add(null);

            _missingDependencies++;
        }

        internal bool SetDependency(int inputIndex, TBuffer buffer)
        {
            _dependencyBuffers[inputIndex] = buffer;

            return Interlocked.Decrement(ref _missingDependencies) == 0;
        }

        internal void AddStep(TNode node)
        {
            if (_actions.Count > 0)
                throw new InvalidOperationException("Node without input and output index mapping can be only added when it's first in the sequence");

            AddStep(node, -1, -1);
        }

        internal void AddStep(IDSP_Node node, int inputIndex, int outputIndex)
        {
            var action = CreateAction(node);
            action.MapInputOutput(inputIndex, outputIndex);
            _actions.Add(action);
        }

        protected abstract TAction CreateAction(IDSP_Node node);

        internal void RegisterDependency(IOutput output, int inputIndex, TSequence targetSequence)
        {
            var action = FindAction(output);

            targetSequence.AllocateDependency(inputIndex);

            var outputIndex = output.FindLinearOutputIndex();

            action.RequestDepedency(targetSequence, inputIndex, outputIndex);
        }

        internal void RegisterResultDependency(IOutput output, int resultIndex)
        {
            var action = FindAction(output);

            var outputIndex = output.FindLinearOutputIndex();

            action.RequestResultDependency(outputIndex, resultIndex);
        }

        // Uses linear search, which assumes that the sequences are generally not super long, so it should be better
        // than having some acceleration structure for every search. Could change if profiling shows otherwise
        internal TAction FindAction(IOutput output)
        {
            var node = output.OwnerNode as TNode;

            if (node == null)
                throw new ArgumentException($"Output's owner node isn't node of type {typeof(TNode)}");

            // search from the end, because it's more likely the dependency is for the most recently added
            // node at the end, rather than at the beginning
            for (int i = _actions.Count - 1; i >= 0; i--)
                if (_actions[i].Node == node)
                    return _actions[i];

            throw new ArgumentException("No DSP Action produces given output");
        }

        internal void ScheduleRun(TContext context) => context.EnqueueTask(RunSequence);

        internal void RunSequence(TContext context)
        {
            // Map the initial inputs to the sequence
            context.MapInputBuffers(_dependencyBuffers);

            // Run the actual sequence
            for (int i = 0; i < _actions.Count; i++)
            {
                var action = _actions[i];
                var nextIndex = i + 1;
                
                action.Execute(context, nextIndex == _actions.Count ? null : _actions[nextIndex]);
            }
        }
    }
}
