using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public static class ReflectionHelper
    {
        static ConcurrentDictionary<Type, bool> cachedTypes = new ConcurrentDictionary<Type, bool>();

        public static bool IsUnmanaged(this Type type)
        {
            if (cachedTypes.TryGetValue(type, out var unmanaged))
                return unmanaged;

            bool result;

            if (type.IsPrimitive || type.IsPointer || type.IsEnum)
                result = true;
            else if (type.IsGenericType || !type.IsValueType)
                result = false;
            else
                result = type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                    .All(x => x.FieldType.IsUnmanaged());

            cachedTypes.TryAdd(type, result);

            return result;
        }

        public static bool IsNullable(this Type type)
        {
            if (!type.IsValueType)
                return false;

            if (!type.IsGenericType)
                return false;

            return type.GetGenericTypeDefinition() == typeof(Nullable<>);
        }

        public static string GetNiceTypeName(this Type type, string open = "<", string close = ">")
        {
            if (type.GetGenericArguments().Length == 0)
                return type.Name;

            var genericArguments = type.GetGenericArguments();
            var typeDefeninition = type.Name;

            string unmangledName = typeDefeninition;

            if (unmangledName.Contains("?"))
                return unmangledName;

            // TODO!!! Handle this better
            if (type.IsNested)
                unmangledName = type.DeclaringType.Name + "+" + unmangledName;

            var tickIndex = unmangledName.IndexOf("`");

            if (tickIndex >= 0)
                unmangledName = unmangledName.Substring(0, tickIndex);

            return unmangledName + open +
                string.Join(",", genericArguments.Select(t => t.GetNiceTypeName(open, close)).ToArray()) + close;
        }

        public static MethodInfo FindMethodInHierarchy(this Type type, string name, BindingFlags flags)
        {
            var method = type.GetMethod(name, flags);

            if (method != null)
                return method;

            if (type.BaseType != null)
                return FindMethodInHierarchy(type.BaseType, name, flags);

            return null;
        }

        public static IEnumerable<FieldInfo> EnumerateAllInstanceFields(this Type type, Predicate<Type> filter = null) =>
            type.EnumerateAllInstanceFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public, filter);

        public static IEnumerable<FieldInfo> EnumerateAllInstanceFields(this Type type, BindingFlags bindingFlags, Predicate<Type> filter = null)
        {
            if (type == typeof(object))
                yield break;

            if (filter != null && !filter(type))
                yield break;

            // Do parents first, so the fields are in order going from base -> derived
            foreach (var f in type.BaseType.EnumerateAllInstanceFields(bindingFlags, filter))
                yield return f;

            foreach (var f in type.GetFields(bindingFlags | BindingFlags.DeclaredOnly))
                yield return f;
        }

        public static IEnumerable<PropertyInfo> EnumerateAllProperties(this Type type, BindingFlags bindingFlags, Predicate<Type> filter = null)
        {
            if (type == typeof(object))
                yield break;

            if (filter != null && !filter(type))
                yield break;

            // Do parents first, so the fields are in order going from base -> derived
            foreach (var f in type.BaseType.EnumerateAllProperties(bindingFlags, filter))
                yield return f;

            foreach (var f in type.GetProperties(bindingFlags | BindingFlags.DeclaredOnly))
                yield return f;
        }
    }
}
