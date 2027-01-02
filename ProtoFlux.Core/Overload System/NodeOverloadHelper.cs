using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using System.Threading;

namespace ProtoFlux.Core
{
    public static class NodeOverloadHelper
    {
        static Dictionary<string, NodeOverloadCollection> overloads;
        static CancellationTokenSource generationCancellation;

        static object generationLock = new object();

        static NodeOverloadHelper()
        {
            // TODO!!! Should this be replaced by a more flexible solution? E.g. one that simply just scans
            // the newly loaded assemblies, without forcing everything to be reloaded. It adds some oddities,
            // as if that were to happen, the scanning might take some time and it's possible some code will not
            // get the most up to date list of overloads, so some locking/atomic mechanism should be better
            // perhaps just a list of already scanned assemblies and forcing scan of additional ones, but then
            // we still have to deal with this being called in parallel from multiple threads
            AppDomain.CurrentDomain.AssemblyLoad += CurrentDomain_AssemblyLoad;
        }

        public static NodeOverloadCollection GetOverloads(string name)
        {
            var _overloads = overloads;

            if (overloads == null)
            {
                lock(generationLock)
                    _overloads = SearchOverloads();
            }

            if (_overloads.TryGetValue(name, out var collection))
                return collection;

            // no overloads
            return null;
        }

        public static Dictionary<string, NodeOverloadCollection> SearchOverloads()
        {
            if (overloads != null)
                return overloads;

            var _overloads = new Dictionary<string, NodeOverloadCollection>();

            generationCancellation?.Cancel();
            generationCancellation = new CancellationTokenSource();

            var cancel = generationCancellation.Token;

            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                // We can straight up ignore system assemblies
                if (assembly.FullName.StartsWith("System."))
                    continue;

                if (cancel.IsCancellationRequested)
                    break;

                try
                {
                    foreach (var type in assembly.GetTypes())
                    {
                        if (cancel.IsCancellationRequested)
                            break;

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
                catch(ReflectionTypeLoadException)
                {

                }
            }

            // Re-run
            if (cancel.IsCancellationRequested)
                return SearchOverloads();

            overloads = _overloads;
            return _overloads;
        }

        static void CurrentDomain_AssemblyLoad(object sender, AssemblyLoadEventArgs args)
        {
            // Invalidate the overload list, forcing it to be rescanned
            generationCancellation?.Cancel();
            overloads = null;
        }

        public static Type FindOverload(string name, Type currentType, OverloadSearchContext context)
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
                    bestOverload = context.InstanceType(_overload, currentType);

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
                {
                    if (context.CanAccomodateWithConversion(inputMetadata.InputType, input.Value.type))
                        // type can be accomodated with implicit conversion (less desirable overload)
                        score -= 1000;
                    else
                        // type cannot be accomodated
                        return null;
                }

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
                    {
                        if (context.CanAccomodateWithConversion(listMetadata.TypeConstraint, type.type))
                            // type can be accomodated with implicit conversion (less desirable overload)
                            score -= 1000;
                        else
                            // type cannot be accomodated
                            return null;
                    }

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

                if (!context.CanAccomodate(referenceMetadata.ReferenceType, reference.Value.type))
                {
                    if (context.CanAccomodateWithConversion(referenceMetadata.ReferenceType, reference.Value.type))
                        // the reference can be assigned with implicit conversion (less desirable overload)
                        score -= 1000;
                    else
                        // the reference cannot be assigned, cannot overload
                        return null;
                }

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
