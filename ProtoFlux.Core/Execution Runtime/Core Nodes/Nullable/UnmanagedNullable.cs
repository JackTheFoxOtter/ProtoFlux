using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtoFlux.Core
{
    public readonly struct UnmanagedNullable<T>
        where T : unmanaged
    {
        readonly T _value;
        readonly bool _hasValue;

        public UnmanagedNullable(T value)
        {
            _hasValue = true;
            _value = value;
        }

        public T Value
        {
            get
            {
                if (!_hasValue)
                    throw new InvalidOperationException("UnmanagedNullable has no value!");

                return _value;
            }
        }

        public bool HasValue => _hasValue;

        public static implicit operator T?(UnmanagedNullable<T> unmanagedNullable)
        {
            if (unmanagedNullable.HasValue)
                return unmanagedNullable.Value;
            else
                return null;
        }

        public static implicit operator UnmanagedNullable<T>(T? nullable)
        {
            if (nullable.HasValue)
                return new UnmanagedNullable<T>(nullable.Value);
            else
                return default;
        }

        public static implicit operator UnmanagedNullable<T>(T value) => new UnmanagedNullable<T>(value);
    }
}
