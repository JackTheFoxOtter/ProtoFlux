using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using ProtoFlux.Runtimes.Execution.Nodes.Casts;

namespace ProtoFlux.Core
{
    public static class CastHelper
    {
        static Dictionary<Type, Dictionary<Type, List<Type>>> valueCasts;
        static List<Type> objectCasts;

        public static void SearchCasts()
        {
            if (valueCasts != null)
                return;

            var _valueCasts = new Dictionary<Type, Dictionary<Type, List<Type>>>();
            var _objectCasts = new List<Type>();

            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                try
                {
                    foreach (var type in assembly.GetTypes())
                    {
                        if (type.IsAbstract || type.IsValueType)
                            continue;

                        foreach (var cast in type.GetCustomAttributes<ValueCastAttribute>(true))
                        {
                            if (!_valueCasts.TryGetValue(cast.From, out var map))
                            {
                                map = new Dictionary<Type, List<Type>>();
                                _valueCasts.Add(cast.From, map);
                            }

                            if (!map.TryGetValue(cast.To, out var list))
                            {
                                list = new List<Type>();
                                map.Add(cast.To, list);
                            }

                            list.Add(type);
                        }

                        if (type.GetCustomAttribute<ObjectCastAttribute>(true) != null)
                            _objectCasts.Add(type);
                    }
                }
                catch(ReflectionTypeLoadException)
                {

                }
            }

            valueCasts = _valueCasts;
            objectCasts = _objectCasts;
        }

        public static IReadOnlyList<Type> GetValueCastNodes(Type from, Type to)
        {
            SearchCasts();

            if (!valueCasts.TryGetValue(from, out var map))
                return null;

            if (!map.TryGetValue(to, out var list))
                return null;

            return list;
        }

        public static Type GetCastNode(Type from, Type to, NodeRuntime runtime)
        {
            if(from.IsUnmanaged() && to == typeof(object))
            {
                var compatible = runtime.GetCompatibleNodeType(typeof(ValueToObjectCast<>).MakeGenericType(from));

                if (compatible != null)
                    return compatible;
            }

            if(from.IsValueType && from.IsGenericType && from.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                var compatible = runtime.GetCompatibleNodeType(typeof(NullableToObjectCast<>).MakeGenericType(Nullable.GetUnderlyingType(from)));

                if (compatible != null)
                    return compatible;
            }

            SearchCasts();

            if (from.IsUnmanaged() && to.IsUnmanaged())
            {
                var list = GetValueCastNodes(from, to);

                if (list == null)
                    return null;

                foreach (var cast in list)
                {
                    var compatible = runtime.GetCompatibleNodeType(cast);

                    if (compatible != null)
                        return compatible;
                }
            }

            if((from.IsClass || from.IsInterface) && (to.IsClass || to.IsInterface))
            {
                foreach(var type in objectCasts)
                {
                    var compatible = runtime.GetCompatibleNodeType(type);

                    if (compatible != null)
                        return compatible.MakeGenericType(from, to);
                }
            }

            return null;
        }
    }
}
