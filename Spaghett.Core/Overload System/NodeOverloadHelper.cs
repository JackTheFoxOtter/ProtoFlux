using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace Spaghett.Core
{
    public static class NodeOverloadHelper
    {
        static Dictionary<string, NodeOverloadCollection> overloads;

        public static NodeOverloadCollection GetOverloads(string name)
        {
            if (overloads == null)
                SearchOverloads();

            if (overloads.TryGetValue(name, out var collection))
                return collection;

            // no overloads
            return null;
        }

        public static void SearchOverloads()
        {
            if (overloads != null)
                return;

            var _overloads = new Dictionary<string, NodeOverloadCollection>();

            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                // We can straight up ignore system assemblies
                if (assembly.FullName.StartsWith("System."))
                    continue;

                foreach (var type in assembly.GetTypes())
                {
                    if (type.IsAbstract || type.IsValueType)
                        continue;

                    foreach (var overload in type.GetCustomAttributes<NodeOverloadAttribute>())
                    {
                        if (!_overloads.TryGetValue(overload.OverloadName, out var collection))
                        {
                            collection = new NodeOverloadCollection();
                            _overloads.Add(overload.OverloadName, collection);
                        }

                        collection.Add(type);
                    }
                }
            }

            overloads = _overloads;
        }

        public static Type FindOverload(string name, OverloadSearchContext context)
        {
            if (string.IsNullOrEmpty(name))
                return null;

            var overloads = GetOverloads(name);

            Type bestOverload = null;
            int bestOverloadScore = int.MaxValue;

            foreach(var overload in overloads.Overloads)
            {
                var _overload = context.GetCompatibleNodeType(overload);

                // Skip any incompatible nodes out-right
                if (_overload == null)
                    continue;

                var rank = RankOverload(_overload, context);

                if (rank == null)
                    continue;

                if(rank.Value < bestOverloadScore)
                {
                    bestOverload = context.InstanceType(_overload);

                    if (bestOverload == null)
                        continue;

                    bestOverloadScore = rank.Value;
                }
            }

            // Return what was found
            return bestOverload;
        }

        public static int? RankOverload(Type overload, OverloadSearchContext context)
        {
            var metadata = NodeMetadataHelper.GetMetadata(overload);

            context.BeginNewOverload();

            int score = 0;

            foreach (var input in context.Connections.fixedInputs)
            {
                var inputMetadata = metadata.GetInputByName(input.Key);

                if (inputMetadata == null)
                    return null;

                // check if this input can accomodate the type
                if (!context.CanAccomodate(inputMetadata.InputType, input.Value.type))
                    return null;

                // check if the target runtime is compatible
                if (!context.CanTargetRuntime(inputMetadata, input.Value.runtime))
                    return null;

                score += inputMetadata.InputType.RankType();
            }

            foreach (var list in context.Connections.listInputs)
            {
                var listMetadata = metadata.GetInputListByName(list.Key);

                if (listMetadata == null)
                    return null;

                // the list is unconstrainted, it can accomodate any type
                if (listMetadata.TypeConstraint == null)
                    continue;

                // check if this input can accomodate all the types
                foreach (var type in list.Value)
                {
                    if (type.type == null)
                        continue;

                    if (!context.CanAccomodate(listMetadata.TypeConstraint, type.type))
                        return null;

                    if (!context.CanTargetRuntime(listMetadata, type.runtime))
                        return null;

                    if (listMetadata.TypeConstraint.IsGenericParameter && 
                        !context.UpdateGenericParameter(listMetadata.TypeConstraint, type.type))
                        return null;
                }

                score += listMetadata.TypeConstraint.RankType();
            }

            foreach(var reference in context.Connections.fixedReferences)
            {
                var referenceMetadata = metadata.GetReferenceByName(reference.Key);

                if (referenceMetadata == null)
                    continue;

                // the reference cannot be assigned, cannot overload
                if (!context.CanAccomodate(referenceMetadata.ReferenceType, reference.Value.type))
                    return null;

                // TODO!!! Implicitly allow cross-runtime references? 

                score += referenceMetadata.ReferenceType.RankType();
            }

            // Pass all the tests, is valid!
            return score;
        }

        public static IOutput SkipImplicitCasts(this IOutput source)
        {
            for(; ; )
            {
                if (source == null)
                    return null;

                if (source.OwnerNode is DataImportNode)
                    return source;

                if(source.OwnerNode is ICast cast)
                {
                    if (!cast.IsImplicit)
                        return source;

                    var castSource = source.OwnerNode.GetInputSource(0);

                    if (castSource == null)
                        return source;

                    source = castSource;
                    continue;
                }

                return source;
            }
        }

        public static IOutput GetActualConnectedSource(this IOutput source)
        {
            for (; ; )
            {
                // nothing is connected
                if (source == null)
                    return null;

                if (source.OwnerNode is DataImportNode)
                    return source;

                // not a passthrough node, can just return the type
                if (!source.OwnerNode.IsPassthrough)
                    return source;

                // pass through the node
                source = source.OwnerNode.GetInputSource(0);
            }
        }

        public static Type GetActualConnectedType(this IOutput source) =>
            source.GetActualConnectedSource()?.OutputType;
    }
}
