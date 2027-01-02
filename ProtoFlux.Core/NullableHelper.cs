using Mono.Cecil;
using ProtoFlux.Runtimes.Execution.Nodes;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProtoFlux.Core
{
    public static class NullableHelper
    {
        public static Type GetUnpackNullableNode(Type from, Type to, NodeRuntime runtime)
        {
            if (!from.IsNullable())
                return null;

            if (!to.IsUnmanaged())
                return null;

            if (!Nullable.GetUnderlyingType(from).IsAssignableTo(to))
                return null;

            return runtime.GetCompatibleNodeType(typeof(UnpackNullable<>))?.MakeGenericType(to);
        }

        public static Type GetPackNullableNode(Type from, Type to, NodeRuntime runtime)
        {
            if (!from.IsUnmanaged())
                return null;

            if (!to.IsNullable())
                return null;

            if (!from.IsAssignableTo(Nullable.GetUnderlyingType(to)))
                return null;

            return runtime.GetCompatibleNodeType(typeof(PackNullable<>))?.MakeGenericType(from);
        }
    }
}
