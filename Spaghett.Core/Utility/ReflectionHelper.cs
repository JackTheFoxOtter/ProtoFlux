using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Spaghett.Core
{
    public static class ReflectionHelper
    {
        public static IEnumerable<FieldInfo> EnumerateAllInstanceFields(this Type type, Predicate<Type> filter = null)
        {
            if (type == typeof(object))
                yield break;

            if (filter != null && !filter(type))
                yield break;

            // Do parents first, so the fields are in order going from base -> derived
            foreach (var f in type.BaseType.EnumerateAllInstanceFields(filter))
                yield return f;

            foreach (var f in type.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public
                | BindingFlags.DeclaredOnly))
                yield return f;
        }
    }
}
