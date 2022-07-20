
using Spaghett.Core;

namespace Spaghett.Runtimes.Execution.Nodes
{

		[NodeOverload("Core.Cast.byte_byte")]
		[ValueCast(typeof(byte), typeof(byte))]
		public class Cast_byte_byte : ValueCast<byte, byte>
		{
			protected override byte Compute(ExecutionContext context) => (byte)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.byte_ushort")]
		[ValueCast(typeof(byte), typeof(ushort))]
		public class Cast_byte_ushort : ValueCast<byte, ushort>
		{
			protected override ushort Compute(ExecutionContext context) => (ushort)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.byte_uint")]
		[ValueCast(typeof(byte), typeof(uint))]
		public class Cast_byte_uint : ValueCast<byte, uint>
		{
			protected override uint Compute(ExecutionContext context) => (uint)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.byte_ulong")]
		[ValueCast(typeof(byte), typeof(ulong))]
		public class Cast_byte_ulong : ValueCast<byte, ulong>
		{
			protected override ulong Compute(ExecutionContext context) => (ulong)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.byte_sbyte")]
		[ValueCast(typeof(byte), typeof(sbyte))]
		public class Cast_byte_sbyte : ValueCast<byte, sbyte>
		{
			protected override sbyte Compute(ExecutionContext context) => (sbyte)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.byte_short")]
		[ValueCast(typeof(byte), typeof(short))]
		public class Cast_byte_short : ValueCast<byte, short>
		{
			protected override short Compute(ExecutionContext context) => (short)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.byte_int")]
		[ValueCast(typeof(byte), typeof(int))]
		public class Cast_byte_int : ValueCast<byte, int>
		{
			protected override int Compute(ExecutionContext context) => (int)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.byte_long")]
		[ValueCast(typeof(byte), typeof(long))]
		public class Cast_byte_long : ValueCast<byte, long>
		{
			protected override long Compute(ExecutionContext context) => (long)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.byte_float")]
		[ValueCast(typeof(byte), typeof(float))]
		public class Cast_byte_float : ValueCast<byte, float>
		{
			protected override float Compute(ExecutionContext context) => (float)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.byte_double")]
		[ValueCast(typeof(byte), typeof(double))]
		public class Cast_byte_double : ValueCast<byte, double>
		{
			protected override double Compute(ExecutionContext context) => (double)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.byte_decimal")]
		[ValueCast(typeof(byte), typeof(decimal))]
		public class Cast_byte_decimal : ValueCast<byte, decimal>
		{
			protected override decimal Compute(ExecutionContext context) => (decimal)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.ushort_byte")]
		[ValueCast(typeof(ushort), typeof(byte))]
		public class Cast_ushort_byte : ValueCast<ushort, byte>
		{
			protected override byte Compute(ExecutionContext context) => (byte)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.ushort_ushort")]
		[ValueCast(typeof(ushort), typeof(ushort))]
		public class Cast_ushort_ushort : ValueCast<ushort, ushort>
		{
			protected override ushort Compute(ExecutionContext context) => (ushort)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.ushort_uint")]
		[ValueCast(typeof(ushort), typeof(uint))]
		public class Cast_ushort_uint : ValueCast<ushort, uint>
		{
			protected override uint Compute(ExecutionContext context) => (uint)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.ushort_ulong")]
		[ValueCast(typeof(ushort), typeof(ulong))]
		public class Cast_ushort_ulong : ValueCast<ushort, ulong>
		{
			protected override ulong Compute(ExecutionContext context) => (ulong)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.ushort_sbyte")]
		[ValueCast(typeof(ushort), typeof(sbyte))]
		public class Cast_ushort_sbyte : ValueCast<ushort, sbyte>
		{
			protected override sbyte Compute(ExecutionContext context) => (sbyte)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.ushort_short")]
		[ValueCast(typeof(ushort), typeof(short))]
		public class Cast_ushort_short : ValueCast<ushort, short>
		{
			protected override short Compute(ExecutionContext context) => (short)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.ushort_int")]
		[ValueCast(typeof(ushort), typeof(int))]
		public class Cast_ushort_int : ValueCast<ushort, int>
		{
			protected override int Compute(ExecutionContext context) => (int)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.ushort_long")]
		[ValueCast(typeof(ushort), typeof(long))]
		public class Cast_ushort_long : ValueCast<ushort, long>
		{
			protected override long Compute(ExecutionContext context) => (long)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.ushort_float")]
		[ValueCast(typeof(ushort), typeof(float))]
		public class Cast_ushort_float : ValueCast<ushort, float>
		{
			protected override float Compute(ExecutionContext context) => (float)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.ushort_double")]
		[ValueCast(typeof(ushort), typeof(double))]
		public class Cast_ushort_double : ValueCast<ushort, double>
		{
			protected override double Compute(ExecutionContext context) => (double)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.ushort_decimal")]
		[ValueCast(typeof(ushort), typeof(decimal))]
		public class Cast_ushort_decimal : ValueCast<ushort, decimal>
		{
			protected override decimal Compute(ExecutionContext context) => (decimal)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.uint_byte")]
		[ValueCast(typeof(uint), typeof(byte))]
		public class Cast_uint_byte : ValueCast<uint, byte>
		{
			protected override byte Compute(ExecutionContext context) => (byte)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.uint_ushort")]
		[ValueCast(typeof(uint), typeof(ushort))]
		public class Cast_uint_ushort : ValueCast<uint, ushort>
		{
			protected override ushort Compute(ExecutionContext context) => (ushort)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.uint_uint")]
		[ValueCast(typeof(uint), typeof(uint))]
		public class Cast_uint_uint : ValueCast<uint, uint>
		{
			protected override uint Compute(ExecutionContext context) => (uint)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.uint_ulong")]
		[ValueCast(typeof(uint), typeof(ulong))]
		public class Cast_uint_ulong : ValueCast<uint, ulong>
		{
			protected override ulong Compute(ExecutionContext context) => (ulong)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.uint_sbyte")]
		[ValueCast(typeof(uint), typeof(sbyte))]
		public class Cast_uint_sbyte : ValueCast<uint, sbyte>
		{
			protected override sbyte Compute(ExecutionContext context) => (sbyte)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.uint_short")]
		[ValueCast(typeof(uint), typeof(short))]
		public class Cast_uint_short : ValueCast<uint, short>
		{
			protected override short Compute(ExecutionContext context) => (short)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.uint_int")]
		[ValueCast(typeof(uint), typeof(int))]
		public class Cast_uint_int : ValueCast<uint, int>
		{
			protected override int Compute(ExecutionContext context) => (int)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.uint_long")]
		[ValueCast(typeof(uint), typeof(long))]
		public class Cast_uint_long : ValueCast<uint, long>
		{
			protected override long Compute(ExecutionContext context) => (long)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.uint_float")]
		[ValueCast(typeof(uint), typeof(float))]
		public class Cast_uint_float : ValueCast<uint, float>
		{
			protected override float Compute(ExecutionContext context) => (float)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.uint_double")]
		[ValueCast(typeof(uint), typeof(double))]
		public class Cast_uint_double : ValueCast<uint, double>
		{
			protected override double Compute(ExecutionContext context) => (double)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.uint_decimal")]
		[ValueCast(typeof(uint), typeof(decimal))]
		public class Cast_uint_decimal : ValueCast<uint, decimal>
		{
			protected override decimal Compute(ExecutionContext context) => (decimal)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.ulong_byte")]
		[ValueCast(typeof(ulong), typeof(byte))]
		public class Cast_ulong_byte : ValueCast<ulong, byte>
		{
			protected override byte Compute(ExecutionContext context) => (byte)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.ulong_ushort")]
		[ValueCast(typeof(ulong), typeof(ushort))]
		public class Cast_ulong_ushort : ValueCast<ulong, ushort>
		{
			protected override ushort Compute(ExecutionContext context) => (ushort)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.ulong_uint")]
		[ValueCast(typeof(ulong), typeof(uint))]
		public class Cast_ulong_uint : ValueCast<ulong, uint>
		{
			protected override uint Compute(ExecutionContext context) => (uint)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.ulong_ulong")]
		[ValueCast(typeof(ulong), typeof(ulong))]
		public class Cast_ulong_ulong : ValueCast<ulong, ulong>
		{
			protected override ulong Compute(ExecutionContext context) => (ulong)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.ulong_sbyte")]
		[ValueCast(typeof(ulong), typeof(sbyte))]
		public class Cast_ulong_sbyte : ValueCast<ulong, sbyte>
		{
			protected override sbyte Compute(ExecutionContext context) => (sbyte)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.ulong_short")]
		[ValueCast(typeof(ulong), typeof(short))]
		public class Cast_ulong_short : ValueCast<ulong, short>
		{
			protected override short Compute(ExecutionContext context) => (short)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.ulong_int")]
		[ValueCast(typeof(ulong), typeof(int))]
		public class Cast_ulong_int : ValueCast<ulong, int>
		{
			protected override int Compute(ExecutionContext context) => (int)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.ulong_long")]
		[ValueCast(typeof(ulong), typeof(long))]
		public class Cast_ulong_long : ValueCast<ulong, long>
		{
			protected override long Compute(ExecutionContext context) => (long)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.ulong_float")]
		[ValueCast(typeof(ulong), typeof(float))]
		public class Cast_ulong_float : ValueCast<ulong, float>
		{
			protected override float Compute(ExecutionContext context) => (float)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.ulong_double")]
		[ValueCast(typeof(ulong), typeof(double))]
		public class Cast_ulong_double : ValueCast<ulong, double>
		{
			protected override double Compute(ExecutionContext context) => (double)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.ulong_decimal")]
		[ValueCast(typeof(ulong), typeof(decimal))]
		public class Cast_ulong_decimal : ValueCast<ulong, decimal>
		{
			protected override decimal Compute(ExecutionContext context) => (decimal)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.sbyte_byte")]
		[ValueCast(typeof(sbyte), typeof(byte))]
		public class Cast_sbyte_byte : ValueCast<sbyte, byte>
		{
			protected override byte Compute(ExecutionContext context) => (byte)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.sbyte_ushort")]
		[ValueCast(typeof(sbyte), typeof(ushort))]
		public class Cast_sbyte_ushort : ValueCast<sbyte, ushort>
		{
			protected override ushort Compute(ExecutionContext context) => (ushort)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.sbyte_uint")]
		[ValueCast(typeof(sbyte), typeof(uint))]
		public class Cast_sbyte_uint : ValueCast<sbyte, uint>
		{
			protected override uint Compute(ExecutionContext context) => (uint)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.sbyte_ulong")]
		[ValueCast(typeof(sbyte), typeof(ulong))]
		public class Cast_sbyte_ulong : ValueCast<sbyte, ulong>
		{
			protected override ulong Compute(ExecutionContext context) => (ulong)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.sbyte_sbyte")]
		[ValueCast(typeof(sbyte), typeof(sbyte))]
		public class Cast_sbyte_sbyte : ValueCast<sbyte, sbyte>
		{
			protected override sbyte Compute(ExecutionContext context) => (sbyte)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.sbyte_short")]
		[ValueCast(typeof(sbyte), typeof(short))]
		public class Cast_sbyte_short : ValueCast<sbyte, short>
		{
			protected override short Compute(ExecutionContext context) => (short)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.sbyte_int")]
		[ValueCast(typeof(sbyte), typeof(int))]
		public class Cast_sbyte_int : ValueCast<sbyte, int>
		{
			protected override int Compute(ExecutionContext context) => (int)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.sbyte_long")]
		[ValueCast(typeof(sbyte), typeof(long))]
		public class Cast_sbyte_long : ValueCast<sbyte, long>
		{
			protected override long Compute(ExecutionContext context) => (long)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.sbyte_float")]
		[ValueCast(typeof(sbyte), typeof(float))]
		public class Cast_sbyte_float : ValueCast<sbyte, float>
		{
			protected override float Compute(ExecutionContext context) => (float)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.sbyte_double")]
		[ValueCast(typeof(sbyte), typeof(double))]
		public class Cast_sbyte_double : ValueCast<sbyte, double>
		{
			protected override double Compute(ExecutionContext context) => (double)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.sbyte_decimal")]
		[ValueCast(typeof(sbyte), typeof(decimal))]
		public class Cast_sbyte_decimal : ValueCast<sbyte, decimal>
		{
			protected override decimal Compute(ExecutionContext context) => (decimal)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.short_byte")]
		[ValueCast(typeof(short), typeof(byte))]
		public class Cast_short_byte : ValueCast<short, byte>
		{
			protected override byte Compute(ExecutionContext context) => (byte)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.short_ushort")]
		[ValueCast(typeof(short), typeof(ushort))]
		public class Cast_short_ushort : ValueCast<short, ushort>
		{
			protected override ushort Compute(ExecutionContext context) => (ushort)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.short_uint")]
		[ValueCast(typeof(short), typeof(uint))]
		public class Cast_short_uint : ValueCast<short, uint>
		{
			protected override uint Compute(ExecutionContext context) => (uint)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.short_ulong")]
		[ValueCast(typeof(short), typeof(ulong))]
		public class Cast_short_ulong : ValueCast<short, ulong>
		{
			protected override ulong Compute(ExecutionContext context) => (ulong)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.short_sbyte")]
		[ValueCast(typeof(short), typeof(sbyte))]
		public class Cast_short_sbyte : ValueCast<short, sbyte>
		{
			protected override sbyte Compute(ExecutionContext context) => (sbyte)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.short_short")]
		[ValueCast(typeof(short), typeof(short))]
		public class Cast_short_short : ValueCast<short, short>
		{
			protected override short Compute(ExecutionContext context) => (short)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.short_int")]
		[ValueCast(typeof(short), typeof(int))]
		public class Cast_short_int : ValueCast<short, int>
		{
			protected override int Compute(ExecutionContext context) => (int)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.short_long")]
		[ValueCast(typeof(short), typeof(long))]
		public class Cast_short_long : ValueCast<short, long>
		{
			protected override long Compute(ExecutionContext context) => (long)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.short_float")]
		[ValueCast(typeof(short), typeof(float))]
		public class Cast_short_float : ValueCast<short, float>
		{
			protected override float Compute(ExecutionContext context) => (float)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.short_double")]
		[ValueCast(typeof(short), typeof(double))]
		public class Cast_short_double : ValueCast<short, double>
		{
			protected override double Compute(ExecutionContext context) => (double)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.short_decimal")]
		[ValueCast(typeof(short), typeof(decimal))]
		public class Cast_short_decimal : ValueCast<short, decimal>
		{
			protected override decimal Compute(ExecutionContext context) => (decimal)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.int_byte")]
		[ValueCast(typeof(int), typeof(byte))]
		public class Cast_int_byte : ValueCast<int, byte>
		{
			protected override byte Compute(ExecutionContext context) => (byte)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.int_ushort")]
		[ValueCast(typeof(int), typeof(ushort))]
		public class Cast_int_ushort : ValueCast<int, ushort>
		{
			protected override ushort Compute(ExecutionContext context) => (ushort)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.int_uint")]
		[ValueCast(typeof(int), typeof(uint))]
		public class Cast_int_uint : ValueCast<int, uint>
		{
			protected override uint Compute(ExecutionContext context) => (uint)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.int_ulong")]
		[ValueCast(typeof(int), typeof(ulong))]
		public class Cast_int_ulong : ValueCast<int, ulong>
		{
			protected override ulong Compute(ExecutionContext context) => (ulong)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.int_sbyte")]
		[ValueCast(typeof(int), typeof(sbyte))]
		public class Cast_int_sbyte : ValueCast<int, sbyte>
		{
			protected override sbyte Compute(ExecutionContext context) => (sbyte)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.int_short")]
		[ValueCast(typeof(int), typeof(short))]
		public class Cast_int_short : ValueCast<int, short>
		{
			protected override short Compute(ExecutionContext context) => (short)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.int_int")]
		[ValueCast(typeof(int), typeof(int))]
		public class Cast_int_int : ValueCast<int, int>
		{
			protected override int Compute(ExecutionContext context) => (int)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.int_long")]
		[ValueCast(typeof(int), typeof(long))]
		public class Cast_int_long : ValueCast<int, long>
		{
			protected override long Compute(ExecutionContext context) => (long)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.int_float")]
		[ValueCast(typeof(int), typeof(float))]
		public class Cast_int_float : ValueCast<int, float>
		{
			protected override float Compute(ExecutionContext context) => (float)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.int_double")]
		[ValueCast(typeof(int), typeof(double))]
		public class Cast_int_double : ValueCast<int, double>
		{
			protected override double Compute(ExecutionContext context) => (double)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.int_decimal")]
		[ValueCast(typeof(int), typeof(decimal))]
		public class Cast_int_decimal : ValueCast<int, decimal>
		{
			protected override decimal Compute(ExecutionContext context) => (decimal)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.long_byte")]
		[ValueCast(typeof(long), typeof(byte))]
		public class Cast_long_byte : ValueCast<long, byte>
		{
			protected override byte Compute(ExecutionContext context) => (byte)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.long_ushort")]
		[ValueCast(typeof(long), typeof(ushort))]
		public class Cast_long_ushort : ValueCast<long, ushort>
		{
			protected override ushort Compute(ExecutionContext context) => (ushort)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.long_uint")]
		[ValueCast(typeof(long), typeof(uint))]
		public class Cast_long_uint : ValueCast<long, uint>
		{
			protected override uint Compute(ExecutionContext context) => (uint)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.long_ulong")]
		[ValueCast(typeof(long), typeof(ulong))]
		public class Cast_long_ulong : ValueCast<long, ulong>
		{
			protected override ulong Compute(ExecutionContext context) => (ulong)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.long_sbyte")]
		[ValueCast(typeof(long), typeof(sbyte))]
		public class Cast_long_sbyte : ValueCast<long, sbyte>
		{
			protected override sbyte Compute(ExecutionContext context) => (sbyte)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.long_short")]
		[ValueCast(typeof(long), typeof(short))]
		public class Cast_long_short : ValueCast<long, short>
		{
			protected override short Compute(ExecutionContext context) => (short)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.long_int")]
		[ValueCast(typeof(long), typeof(int))]
		public class Cast_long_int : ValueCast<long, int>
		{
			protected override int Compute(ExecutionContext context) => (int)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.long_long")]
		[ValueCast(typeof(long), typeof(long))]
		public class Cast_long_long : ValueCast<long, long>
		{
			protected override long Compute(ExecutionContext context) => (long)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.long_float")]
		[ValueCast(typeof(long), typeof(float))]
		public class Cast_long_float : ValueCast<long, float>
		{
			protected override float Compute(ExecutionContext context) => (float)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.long_double")]
		[ValueCast(typeof(long), typeof(double))]
		public class Cast_long_double : ValueCast<long, double>
		{
			protected override double Compute(ExecutionContext context) => (double)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.long_decimal")]
		[ValueCast(typeof(long), typeof(decimal))]
		public class Cast_long_decimal : ValueCast<long, decimal>
		{
			protected override decimal Compute(ExecutionContext context) => (decimal)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.float_byte")]
		[ValueCast(typeof(float), typeof(byte))]
		public class Cast_float_byte : ValueCast<float, byte>
		{
			protected override byte Compute(ExecutionContext context) => (byte)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.float_ushort")]
		[ValueCast(typeof(float), typeof(ushort))]
		public class Cast_float_ushort : ValueCast<float, ushort>
		{
			protected override ushort Compute(ExecutionContext context) => (ushort)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.float_uint")]
		[ValueCast(typeof(float), typeof(uint))]
		public class Cast_float_uint : ValueCast<float, uint>
		{
			protected override uint Compute(ExecutionContext context) => (uint)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.float_ulong")]
		[ValueCast(typeof(float), typeof(ulong))]
		public class Cast_float_ulong : ValueCast<float, ulong>
		{
			protected override ulong Compute(ExecutionContext context) => (ulong)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.float_sbyte")]
		[ValueCast(typeof(float), typeof(sbyte))]
		public class Cast_float_sbyte : ValueCast<float, sbyte>
		{
			protected override sbyte Compute(ExecutionContext context) => (sbyte)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.float_short")]
		[ValueCast(typeof(float), typeof(short))]
		public class Cast_float_short : ValueCast<float, short>
		{
			protected override short Compute(ExecutionContext context) => (short)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.float_int")]
		[ValueCast(typeof(float), typeof(int))]
		public class Cast_float_int : ValueCast<float, int>
		{
			protected override int Compute(ExecutionContext context) => (int)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.float_long")]
		[ValueCast(typeof(float), typeof(long))]
		public class Cast_float_long : ValueCast<float, long>
		{
			protected override long Compute(ExecutionContext context) => (long)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.float_float")]
		[ValueCast(typeof(float), typeof(float))]
		public class Cast_float_float : ValueCast<float, float>
		{
			protected override float Compute(ExecutionContext context) => (float)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.float_double")]
		[ValueCast(typeof(float), typeof(double))]
		public class Cast_float_double : ValueCast<float, double>
		{
			protected override double Compute(ExecutionContext context) => (double)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.float_decimal")]
		[ValueCast(typeof(float), typeof(decimal))]
		public class Cast_float_decimal : ValueCast<float, decimal>
		{
			protected override decimal Compute(ExecutionContext context) => (decimal)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.double_byte")]
		[ValueCast(typeof(double), typeof(byte))]
		public class Cast_double_byte : ValueCast<double, byte>
		{
			protected override byte Compute(ExecutionContext context) => (byte)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.double_ushort")]
		[ValueCast(typeof(double), typeof(ushort))]
		public class Cast_double_ushort : ValueCast<double, ushort>
		{
			protected override ushort Compute(ExecutionContext context) => (ushort)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.double_uint")]
		[ValueCast(typeof(double), typeof(uint))]
		public class Cast_double_uint : ValueCast<double, uint>
		{
			protected override uint Compute(ExecutionContext context) => (uint)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.double_ulong")]
		[ValueCast(typeof(double), typeof(ulong))]
		public class Cast_double_ulong : ValueCast<double, ulong>
		{
			protected override ulong Compute(ExecutionContext context) => (ulong)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.double_sbyte")]
		[ValueCast(typeof(double), typeof(sbyte))]
		public class Cast_double_sbyte : ValueCast<double, sbyte>
		{
			protected override sbyte Compute(ExecutionContext context) => (sbyte)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.double_short")]
		[ValueCast(typeof(double), typeof(short))]
		public class Cast_double_short : ValueCast<double, short>
		{
			protected override short Compute(ExecutionContext context) => (short)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.double_int")]
		[ValueCast(typeof(double), typeof(int))]
		public class Cast_double_int : ValueCast<double, int>
		{
			protected override int Compute(ExecutionContext context) => (int)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.double_long")]
		[ValueCast(typeof(double), typeof(long))]
		public class Cast_double_long : ValueCast<double, long>
		{
			protected override long Compute(ExecutionContext context) => (long)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.double_float")]
		[ValueCast(typeof(double), typeof(float))]
		public class Cast_double_float : ValueCast<double, float>
		{
			protected override float Compute(ExecutionContext context) => (float)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.double_double")]
		[ValueCast(typeof(double), typeof(double))]
		public class Cast_double_double : ValueCast<double, double>
		{
			protected override double Compute(ExecutionContext context) => (double)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.double_decimal")]
		[ValueCast(typeof(double), typeof(decimal))]
		public class Cast_double_decimal : ValueCast<double, decimal>
		{
			protected override decimal Compute(ExecutionContext context) => (decimal)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.decimal_byte")]
		[ValueCast(typeof(decimal), typeof(byte))]
		public class Cast_decimal_byte : ValueCast<decimal, byte>
		{
			protected override byte Compute(ExecutionContext context) => (byte)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.decimal_ushort")]
		[ValueCast(typeof(decimal), typeof(ushort))]
		public class Cast_decimal_ushort : ValueCast<decimal, ushort>
		{
			protected override ushort Compute(ExecutionContext context) => (ushort)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.decimal_uint")]
		[ValueCast(typeof(decimal), typeof(uint))]
		public class Cast_decimal_uint : ValueCast<decimal, uint>
		{
			protected override uint Compute(ExecutionContext context) => (uint)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.decimal_ulong")]
		[ValueCast(typeof(decimal), typeof(ulong))]
		public class Cast_decimal_ulong : ValueCast<decimal, ulong>
		{
			protected override ulong Compute(ExecutionContext context) => (ulong)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.decimal_sbyte")]
		[ValueCast(typeof(decimal), typeof(sbyte))]
		public class Cast_decimal_sbyte : ValueCast<decimal, sbyte>
		{
			protected override sbyte Compute(ExecutionContext context) => (sbyte)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.decimal_short")]
		[ValueCast(typeof(decimal), typeof(short))]
		public class Cast_decimal_short : ValueCast<decimal, short>
		{
			protected override short Compute(ExecutionContext context) => (short)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.decimal_int")]
		[ValueCast(typeof(decimal), typeof(int))]
		public class Cast_decimal_int : ValueCast<decimal, int>
		{
			protected override int Compute(ExecutionContext context) => (int)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.decimal_long")]
		[ValueCast(typeof(decimal), typeof(long))]
		public class Cast_decimal_long : ValueCast<decimal, long>
		{
			protected override long Compute(ExecutionContext context) => (long)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.decimal_float")]
		[ValueCast(typeof(decimal), typeof(float))]
		public class Cast_decimal_float : ValueCast<decimal, float>
		{
			protected override float Compute(ExecutionContext context) => (float)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.decimal_double")]
		[ValueCast(typeof(decimal), typeof(double))]
		public class Cast_decimal_double : ValueCast<decimal, double>
		{
			protected override double Compute(ExecutionContext context) => (double)Input.ReadValue(context);
		}

		
		[NodeOverload("Core.Cast.decimal_decimal")]
		[ValueCast(typeof(decimal), typeof(decimal))]
		public class Cast_decimal_decimal : ValueCast<decimal, decimal>
		{
			protected override decimal Compute(ExecutionContext context) => (decimal)Input.ReadValue(context);
		}

		}