using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace ProtoFlux.Core
{
    public enum PrimitiveClass
    {
        NONE,
        Boolean,
        Char,
        String,
        SignedInteger,
        UnsignedInteger,
        FloatingPoint,
    }

    public static class TypeHelper
    {
        public static int RankType(this Type type)
        {
            if (ClassifyPrimitive(type) != PrimitiveClass.NONE)
                return GetPrimitiveRanking(type);

            // Generic parameter is worse match. Prefer ones with more constraints
            if (type.IsGenericParameter)
            {
                var baseScore = 500;

                var attributes = type.GenericParameterAttributes;

                // prefer value types over references
                if (attributes.HasFlag(GenericParameterAttributes.NotNullableValueTypeConstraint))
                    baseScore -= 100;

                if (attributes.HasFlag(GenericParameterAttributes.ReferenceTypeConstraint))
                    baseScore += 100;

                if (attributes.HasFlag(GenericParameterAttributes.DefaultConstructorConstraint))
                    baseScore -= 50;

                baseScore -= type.GetGenericParameterConstraints().Length;

                return baseScore;
            }
            else if (type.ContainsGenericParameters)
            {
                var total = 0;

                foreach (var param in type.GetGenericArguments())
                    total += param.RankType();

                return total;
            }

            return 1000000;
        }

        public static int GetPrimitiveRanking(this Type type)
        {
            if (type == typeof(bool) || type == typeof(char) || type == typeof(string))
                return 1;

            if (type == typeof(byte) || type == typeof(sbyte))
                return 2;

            if (type == typeof(ushort) || type == typeof(short))
                return 3;

            if (type == typeof(uint) || type == typeof(int))
                return 4;

            if (type == typeof(ulong) || type == typeof(long))
                return 5;

            if (type == typeof(float))
                return 6;

            if (type == typeof(double))
                return 7;

            if (type == typeof(decimal))
                return 8;

            throw new ArgumentException("Invalid primitive type: " + type);
        }

        public static bool CanImplicitlyConvertTo(Type from, Type to)
        {
            // Anything can always be converted to object implicitly
            if (to == typeof(object))
                return true;

            if (from.IsNullable() && to.IsUnmanaged() && CanImplicitlyConvertTo(Nullable.GetUnderlyingType(from), to))
                // From is nullable and can be implicitly unpacked into to
                return true;

            if (from.IsUnmanaged() && to.IsNullable() && CanImplicitlyConvertTo(from, Nullable.GetUnderlyingType(to)))
                // From can be implicitly packed as nullable into to
                return true;

            var fromClass = ClassifyPrimitive(from);
            var toClass = ClassifyPrimitive(to);

            if (fromClass == PrimitiveClass.NONE || toClass == PrimitiveClass.NONE)
                return to.IsAssignableFrom(from);

            var fromRank = from.GetPrimitiveClassRank();
            var toRank = to.GetPrimitiveClassRank();

            if (fromClass == toClass)
                return toRank >= fromRank;

            if(toClass == PrimitiveClass.String && fromClass == PrimitiveClass.Char)
                return true;

            if (!toClass.CanAccomodate(fromClass))
                return false;

            // converting from unsigned to signed needs to have a higher rank
            if (toClass == PrimitiveClass.SignedInteger && fromClass == PrimitiveClass.UnsignedInteger)
                return toRank > fromRank;

            return true;
        }

        public static bool CanExplicitlyConvertTo(Type from, Type to)
        {
            if (from.IsNullable() && to.IsUnmanaged() && CanExplicitlyConvertTo(Nullable.GetUnderlyingType(from), to))
                // From is nullable and can be explicitly unpacked into to
                return true;

            if (from.IsUnmanaged() && to.IsNullable() && CanExplicitlyConvertTo(from, Nullable.GetUnderlyingType(to)))
                // From can be explicitly packed as nullable into to
                return true;

            // Classes and interfaces can always be explicitly converted to each other
            if ((from.IsInterface || from.IsClass) && (to.IsInterface || to.IsClass))
                return true;

            var fromClass = ClassifyPrimitive(from);
            var toClass = ClassifyPrimitive(to);

            var fromIsNumber = fromClass == PrimitiveClass.SignedInteger || fromClass == PrimitiveClass.UnsignedInteger
                || fromClass == PrimitiveClass.FloatingPoint;

            var toIsNumber = toClass == PrimitiveClass.SignedInteger || toClass == PrimitiveClass.UnsignedInteger
                || toClass == PrimitiveClass.FloatingPoint;
            
            // Numbers can always be explicitly cast to each other (though this might incur data loss)
            if (fromIsNumber && toIsNumber)
                return true;

            return false;
        }

        public static Type CombineTypes(Type a, Type b)
        {
            if (a == b)
                return a;

            var aClass = ClassifyPrimitive(a);
            var bClass = ClassifyPrimitive(b);

            if (aClass == PrimitiveClass.NONE || bClass == PrimitiveClass.NONE)
                return null;

            var aRank = a.GetPrimitiveClassRank();
            var bRank = b.GetPrimitiveClassRank();

            if (aRank < 0 || bRank < 0)
                return null;

            if (aClass == bClass)
            {
                if (aRank > bRank)
                    return a;
                else
                    return b;
            }
            else if (aClass.CanAccomodate(bClass))
                return AccomodatePrimitive(aClass, b);
            else if (bClass.CanAccomodate(aClass))
                return AccomodatePrimitive(bClass, a);

            return null;
        }

        public static Type AccomodatePrimitive(PrimitiveClass primitiveClass, Type target)
        {
            var targetRank = target.GetPrimitiveClassRank();
            var type = GetPrimitive(primitiveClass, targetRank + 1);

            if (type != null)
                return type;

            // if integers cannot be accomodated, switch to floating point
            if (primitiveClass == PrimitiveClass.SignedInteger || primitiveClass == PrimitiveClass.UnsignedInteger)
                return typeof(float);

            return null;
        }

        public static int GetPrimitiveClassRank(this Type type)
        {
            if (type == typeof(sbyte) || type == typeof(byte) || type == typeof(float))
                return 0;

            if (type == typeof(ushort) || type == typeof(short) || type == typeof(double))
                return 1;

            if (type == typeof(uint) || type == typeof(int))
                return 2;

            if (type == typeof(ulong) || type == typeof(long))
                return 3;

            return -1;
        }

        public static int GetPrimitiveClassMaxRank(this PrimitiveClass primitiveClass)
        {
            switch (primitiveClass)
            {
                case PrimitiveClass.Boolean: return 0;
                case PrimitiveClass.SignedInteger: return 3;
                case PrimitiveClass.UnsignedInteger: return 3;
                case PrimitiveClass.FloatingPoint: return 1;
                case PrimitiveClass.String: return 0;
                case PrimitiveClass.Char: return 0;
                default: return -1;
            }
        }

        public static Type GetPrimitive(this PrimitiveClass primitiveClass, int rank)
        {
            switch (primitiveClass)
            {
                case PrimitiveClass.SignedInteger:
                    switch (rank)
                    {
                        case 0: return typeof(sbyte);
                        case 1: return typeof(short);
                        case 2: return typeof(int);
                        case 3: return typeof(long);
                    }
                    break;

                case PrimitiveClass.UnsignedInteger:
                    switch (rank)
                    {
                        case 0: return typeof(byte);
                        case 1: return typeof(ushort);
                        case 2: return typeof(uint);
                        case 3: return typeof(ulong);
                    }
                    break;

                case PrimitiveClass.FloatingPoint:
                    switch (rank)
                    {
                        case 0: return typeof(float);
                        case 1: return typeof(double);
                    }
                    break;
            }

            return null;
        }

        public static bool CanAccomodate(this PrimitiveClass source, PrimitiveClass target)
        {
            if (source == target)
                return true;

            switch (source)
            {
                case PrimitiveClass.SignedInteger:
                    return target == PrimitiveClass.UnsignedInteger;

                case PrimitiveClass.FloatingPoint:
                    return target == PrimitiveClass.SignedInteger || target == PrimitiveClass.UnsignedInteger;

                case PrimitiveClass.String:
                    return target == PrimitiveClass.Char;

                default:
                    return false;
            }
        }

        public static PrimitiveClass ClassifyPrimitive(this Type type)
        {
            if (type == typeof(bool))
                return PrimitiveClass.Boolean;

            if (type == typeof(char))
                return PrimitiveClass.Char;

            if (type == typeof(string))
                return PrimitiveClass.String;

            if (type == typeof(byte) ||
                type == typeof(ushort) ||
                type == typeof(uint) ||
                type == typeof(ulong))
                return PrimitiveClass.UnsignedInteger;

            if (type == typeof(sbyte) ||
                type == typeof(short) ||
                type == typeof(int) ||
                type == typeof(long))
                return PrimitiveClass.SignedInteger;

            if (type == typeof(float) ||
                type == typeof(double) ||
                type == typeof(decimal))
                return PrimitiveClass.FloatingPoint;

            return PrimitiveClass.NONE;
        }
    }
}
