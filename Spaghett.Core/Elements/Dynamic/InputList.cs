using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public abstract class InputListBase : IInputList
    {
        abstract class Input
        {
            public abstract IOutput GenericSource { get; set; }
            public abstract Type InputType { get; }
            public abstract DataClass DataClass { get; }
            public abstract object DefaultValue { get; }
        }

        class Input<T> : Input, IInput<T>
        {
            public IOutput<T> Source { get; set; }
            public override Type InputType => typeof(T);

            public override IOutput GenericSource
            {
                get => Source;
                set => Source = (IOutput<T>)value;
            }

            // TODO!!! Should do more advanced analysis? Check if T is actually unmanaged value type?
            public override DataClass DataClass => typeof(T).IsValueType ? DataClass.Value : DataClass.Object;
            public override object DefaultValue => default(T);

            IOutput IInput.Source => Source;
        }

        List<Input> _inputs = new List<Input>();

        public int Count => _inputs.Count;

        public IInput<T> GetInput<T>(int index) => (IInput<T>)_inputs[index];
        public IInput<T> AddInput<T>(IOutput<T> source = null)
        {
            var input = new Input<T>();
            input.Source = source;

            _inputs.Add(input);
            return input;
        }

        public void RemoveInput() => _inputs.RemoveAt(_inputs.Count - 1);
        public void Clear() => _inputs.Clear();

        public IOutput GetInputSource(int index) => _inputs[index].GenericSource;

        public void SetInputSource(int index, IOutput source) => SetInputSource(index, source, true);
        public void SetInputSource(int index, IOutput source, bool changeType)
        {
            var input = _inputs[index];

            if (source.OutputType != input.InputType)
            {
                if (!changeType)
                    throw new InvalidOperationException($"Type mismatch. Input is of type: {input.InputType}");

                var newType = typeof(Input<>).MakeGenericType(source.OutputType);
                input = (Input)Activator.CreateInstance(newType);

                _inputs[index] = input;
            }

            input.GenericSource = source;
        }

        public Type GetInputType(int index) => _inputs[index].InputType;
        public DataClass GetDataClass(int index) => _inputs[index].DataClass;
        public object GetDefaultValue(int index) => _inputs[index].DefaultValue;

        public void AddInput(IOutput source)
        {
            var type = typeof(Input<>).MakeGenericType(source.OutputType);
            var input = (Input)Activator.CreateInstance(type);
            input.GenericSource = source;

            _inputs.Add(input);
        }
    }

    public class InputList : InputListBase
    {
      
    }

    public class ArgumentList : InputListBase
    {

    }
}
