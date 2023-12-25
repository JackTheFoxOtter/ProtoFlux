using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace ProtoFlux.Core
{
    public static class NodeMetadataHelper
    {
        static ConcurrentDictionary<Type, NodeMetadata> _metadataCache = new ConcurrentDictionary<Type, NodeMetadata>();

        public static NodeMetadata GetMetadata(Type type)
        {
            if (_metadataCache.TryGetValue(type, out var metadata))
                return metadata;

            metadata = new NodeMetadata();

            var overload = type.GetCustomAttribute<NodeOverloadAttribute>();

            if (overload != null)
                metadata.Overload = overload.OverloadName;

            var name = type.GetCustomAttribute<NodeNameAttribute>();

            if (name != null)
                metadata.Name = name.Name;
            else if(metadata.Overload != null)
            {
                var index = metadata.Overload.LastIndexOf('.');

                if (index >= 0)
                    metadata.Name = metadata.Overload.Substring(index + 1);
                else
                    metadata.Name = metadata.Overload;
            }

            foreach (var field in type.EnumerateAllInstanceFields(BindingFlags.Public | BindingFlags.Instance))
            {
                var attributes = field.GetCustomAttributes(true);
                object defaultValue = null;

                foreach (var attribute in attributes)
                    if (attribute.GetType() == typeof(DefaultValueAttribute))
                    {
                        defaultValue = ((DefaultValueAttribute)attribute).Value;
                        break;
                    }

                if (defaultValue == null)
                {
                    // check default value field
                    var prop = type.EnumerateAllProperties(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                        .FirstOrDefault(p => p.Name == field.Name + "Default");

                    if (prop != null && !prop.PropertyType.ContainsGenericParameters && prop.PropertyType == field.FieldType.GetGenericArguments()[0])
                        defaultValue = prop.GetValue(null);
                }

                if (typeof(IInputList).IsAssignableFrom(field.FieldType))
                    metadata.DynamicInputs.Add(new InputListMetadata(metadata.DynamicInputCount, field, defaultValue));
                else if (typeof(IOutputList).IsAssignableFrom(field.FieldType))
                    metadata.DynamicOutputs.Add(new OutputListMetadata(metadata.DynamicOutputCount, field));
                else if (field.FieldType.IsGenericType)
                {
                    var genericDefinition = field.FieldType.GetGenericTypeDefinition();

                    if (genericDefinition == typeof(ValueArgument<>) || genericDefinition == typeof(ValueInput<>))
                    {
                        if (defaultValue == null && !field.FieldType.ContainsGenericParameters)
                            defaultValue = Activator.CreateInstance(field.FieldType.GenericTypeArguments[0]);

                        metadata.FixedInputs.Add(new InputMetadata(metadata.FixedInputs.Count, field, DataClass.Value, defaultValue));
                    }
                    else if (genericDefinition == typeof(ObjectArgument<>) || genericDefinition == typeof(ObjectInput<>))
                        metadata.FixedInputs.Add(new InputMetadata(metadata.FixedInputs.Count, field, DataClass.Object, defaultValue));
                    else if (genericDefinition == typeof(ValueOutput<>))
                        metadata.FixedOutputs.Add(new OutputMetadata(metadata.FixedOutputCount, field, DataClass.Value));
                    else if (genericDefinition == typeof(ObjectOutput<>))
                        metadata.FixedOutputs.Add(new OutputMetadata(metadata.FixedOutputCount, field, DataClass.Object));
                    else if (genericDefinition == typeof(Reference<>))
                        metadata.FixedReferences.Add(new ReferenceMetadata(metadata.FixedReferenceCount, field));
                    else if (genericDefinition == typeof(GlobalRef<>))
                        metadata.FixedGlobalRefs.Add(new GlobalRefMetadata(metadata.FixedGlobalRefCount, field));
                }
                else if (typeof(IImpulse).IsAssignableFrom(field.FieldType))
                    metadata.FixedImpulses.Add(new ImpulseMetadata(metadata.FixedImpulseCount, field));
                else if (typeof(IImpulseList).IsAssignableFrom(field.FieldType))
                    metadata.DynamicImpulses.Add(new ImpulseListMetadata(metadata.DynamicImpulseCount, field));
                else if (field.FieldType == typeof(Operation))
                    metadata.FixedOperations.Add(new OperationMetadata(metadata.FixedOperationCount, field));
                else if (field.FieldType == typeof(SyncOperationList))
                    metadata.DynamicOperations.Add(new OperationListMetadata(metadata.DynamicOperationCount, field, true, false));
                else if (field.FieldType == typeof(AsyncOperation))
                    metadata.FixedOperations.Add(new OperationMetadata(metadata.FixedOperationCount, field));
                else if (field.FieldType == typeof(AsyncOperationList))
                    metadata.DynamicOperations.Add(new OperationListMetadata(metadata.DynamicOperationCount, field, false, true));
                else if (field.FieldType == typeof(MixedOperationList))
                    metadata.DynamicOperations.Add(new OperationListMetadata(metadata.DynamicOperationCount, field, true, true));
                else if (field.FieldType == typeof(GlobalRefList))
                    metadata.DynamicGlobalRefs.Add(new GlobalRefListMetadata(metadata.DynamicGlobalRefCount, field));
            }

            // TODO!!! Can be both self-output and have additional outputs?
            var interfaces = type.GetInterfaces();
            foreach (var i in interfaces)
            {
                if (i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IOutput<>))
                {
                    var outputType = i.GenericTypeArguments[0];

                    var dataClass = outputType.IsValueType ? DataClass.Value : DataClass.Object;

                    if (interfaces.Any(ii => ii.IsGenericType && ii.GetGenericTypeDefinition() == typeof(IValueOutput<>)))
                        dataClass = DataClass.Value;
                    else if (interfaces.Any(ii => ii.IsGenericType && ii.GetGenericTypeDefinition() == typeof(IObjectOutput<>)))
                        dataClass = DataClass.Object;

                    metadata.FixedOutputs.Add(new OutputMetadata(metadata.FixedOutputCount, type, i.GenericTypeArguments[0], dataClass));
                }

                if (i == typeof(ISyncOperation))
                    metadata.FixedOperations.Add(new OperationMetadata(metadata.FixedOperationCount, false, type));
                else if (i == typeof(IAsyncOperation))
                    metadata.FixedOperations.Add(new OperationMetadata(metadata.FixedOperationCount, true, type));
            }

            if(type.GetCustomAttribute<PassthroughNodeAttribute>() != null)
            {
                if (metadata.FixedInputCount != 1 && metadata.FixedOutputCount != 1 &&
                    metadata.DynamicInputCount > 0 && metadata.DynamicOutputCount > 0)
                    throw new Exception("Passthrough nodes must have exactly 1 input and 1 output");

                metadata.IsPassthrough = true;
            }

            metadata.IsPotentiallyListeningToChanges = metadata.FixedInputs.Any(i => i.IsPotentiallyListeningToChanges) ||
                metadata.DynamicInputs.Any(i => i.IsPotentiallyListeningToChanges);

            metadata.ComputeMetadata();

            _metadataCache.TryAdd(type, metadata);

            return metadata;
        }
    }
}
