
using ProtoFlux.Core;
using ProtoFlux.Runtimes.Execution;
using ProtoFlux.Runtimes.Execution.Nodes.Casts;

namespace ProtoFlux.Core.TestNodes
{

		[ValueCast(typeof(byte), typeof(byte))]
		public class TestCast_byte_byte : ValueCast<byte, byte>
		{
			protected override byte Compute(ExecutionContext context) => (byte)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(byte), typeof(ushort))]
		public class TestCast_byte_ushort : ValueCast<byte, ushort>
		{
			protected override ushort Compute(ExecutionContext context) => (ushort)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(byte), typeof(uint))]
		public class TestCast_byte_uint : ValueCast<byte, uint>
		{
			protected override uint Compute(ExecutionContext context) => (uint)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(byte), typeof(ulong))]
		public class TestCast_byte_ulong : ValueCast<byte, ulong>
		{
			protected override ulong Compute(ExecutionContext context) => (ulong)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(byte), typeof(sbyte))]
		public class TestCast_byte_sbyte : ValueCast<byte, sbyte>
		{
			protected override sbyte Compute(ExecutionContext context) => (sbyte)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(byte), typeof(short))]
		public class TestCast_byte_short : ValueCast<byte, short>
		{
			protected override short Compute(ExecutionContext context) => (short)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(byte), typeof(int))]
		public class TestCast_byte_int : ValueCast<byte, int>
		{
			protected override int Compute(ExecutionContext context) => (int)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(byte), typeof(long))]
		public class TestCast_byte_long : ValueCast<byte, long>
		{
			protected override long Compute(ExecutionContext context) => (long)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(byte), typeof(float))]
		public class TestCast_byte_float : ValueCast<byte, float>
		{
			protected override float Compute(ExecutionContext context) => (float)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(byte), typeof(double))]
		public class TestCast_byte_double : ValueCast<byte, double>
		{
			protected override double Compute(ExecutionContext context) => (double)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(byte), typeof(decimal))]
		public class TestCast_byte_decimal : ValueCast<byte, decimal>
		{
			protected override decimal Compute(ExecutionContext context) => (decimal)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(ushort), typeof(byte))]
		public class TestCast_ushort_byte : ValueCast<ushort, byte>
		{
			protected override byte Compute(ExecutionContext context) => (byte)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(ushort), typeof(ushort))]
		public class TestCast_ushort_ushort : ValueCast<ushort, ushort>
		{
			protected override ushort Compute(ExecutionContext context) => (ushort)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(ushort), typeof(uint))]
		public class TestCast_ushort_uint : ValueCast<ushort, uint>
		{
			protected override uint Compute(ExecutionContext context) => (uint)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(ushort), typeof(ulong))]
		public class TestCast_ushort_ulong : ValueCast<ushort, ulong>
		{
			protected override ulong Compute(ExecutionContext context) => (ulong)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(ushort), typeof(sbyte))]
		public class TestCast_ushort_sbyte : ValueCast<ushort, sbyte>
		{
			protected override sbyte Compute(ExecutionContext context) => (sbyte)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(ushort), typeof(short))]
		public class TestCast_ushort_short : ValueCast<ushort, short>
		{
			protected override short Compute(ExecutionContext context) => (short)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(ushort), typeof(int))]
		public class TestCast_ushort_int : ValueCast<ushort, int>
		{
			protected override int Compute(ExecutionContext context) => (int)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(ushort), typeof(long))]
		public class TestCast_ushort_long : ValueCast<ushort, long>
		{
			protected override long Compute(ExecutionContext context) => (long)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(ushort), typeof(float))]
		public class TestCast_ushort_float : ValueCast<ushort, float>
		{
			protected override float Compute(ExecutionContext context) => (float)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(ushort), typeof(double))]
		public class TestCast_ushort_double : ValueCast<ushort, double>
		{
			protected override double Compute(ExecutionContext context) => (double)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(ushort), typeof(decimal))]
		public class TestCast_ushort_decimal : ValueCast<ushort, decimal>
		{
			protected override decimal Compute(ExecutionContext context) => (decimal)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(uint), typeof(byte))]
		public class TestCast_uint_byte : ValueCast<uint, byte>
		{
			protected override byte Compute(ExecutionContext context) => (byte)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(uint), typeof(ushort))]
		public class TestCast_uint_ushort : ValueCast<uint, ushort>
		{
			protected override ushort Compute(ExecutionContext context) => (ushort)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(uint), typeof(uint))]
		public class TestCast_uint_uint : ValueCast<uint, uint>
		{
			protected override uint Compute(ExecutionContext context) => (uint)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(uint), typeof(ulong))]
		public class TestCast_uint_ulong : ValueCast<uint, ulong>
		{
			protected override ulong Compute(ExecutionContext context) => (ulong)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(uint), typeof(sbyte))]
		public class TestCast_uint_sbyte : ValueCast<uint, sbyte>
		{
			protected override sbyte Compute(ExecutionContext context) => (sbyte)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(uint), typeof(short))]
		public class TestCast_uint_short : ValueCast<uint, short>
		{
			protected override short Compute(ExecutionContext context) => (short)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(uint), typeof(int))]
		public class TestCast_uint_int : ValueCast<uint, int>
		{
			protected override int Compute(ExecutionContext context) => (int)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(uint), typeof(long))]
		public class TestCast_uint_long : ValueCast<uint, long>
		{
			protected override long Compute(ExecutionContext context) => (long)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(uint), typeof(float))]
		public class TestCast_uint_float : ValueCast<uint, float>
		{
			protected override float Compute(ExecutionContext context) => (float)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(uint), typeof(double))]
		public class TestCast_uint_double : ValueCast<uint, double>
		{
			protected override double Compute(ExecutionContext context) => (double)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(uint), typeof(decimal))]
		public class TestCast_uint_decimal : ValueCast<uint, decimal>
		{
			protected override decimal Compute(ExecutionContext context) => (decimal)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(ulong), typeof(byte))]
		public class TestCast_ulong_byte : ValueCast<ulong, byte>
		{
			protected override byte Compute(ExecutionContext context) => (byte)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(ulong), typeof(ushort))]
		public class TestCast_ulong_ushort : ValueCast<ulong, ushort>
		{
			protected override ushort Compute(ExecutionContext context) => (ushort)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(ulong), typeof(uint))]
		public class TestCast_ulong_uint : ValueCast<ulong, uint>
		{
			protected override uint Compute(ExecutionContext context) => (uint)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(ulong), typeof(ulong))]
		public class TestCast_ulong_ulong : ValueCast<ulong, ulong>
		{
			protected override ulong Compute(ExecutionContext context) => (ulong)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(ulong), typeof(sbyte))]
		public class TestCast_ulong_sbyte : ValueCast<ulong, sbyte>
		{
			protected override sbyte Compute(ExecutionContext context) => (sbyte)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(ulong), typeof(short))]
		public class TestCast_ulong_short : ValueCast<ulong, short>
		{
			protected override short Compute(ExecutionContext context) => (short)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(ulong), typeof(int))]
		public class TestCast_ulong_int : ValueCast<ulong, int>
		{
			protected override int Compute(ExecutionContext context) => (int)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(ulong), typeof(long))]
		public class TestCast_ulong_long : ValueCast<ulong, long>
		{
			protected override long Compute(ExecutionContext context) => (long)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(ulong), typeof(float))]
		public class TestCast_ulong_float : ValueCast<ulong, float>
		{
			protected override float Compute(ExecutionContext context) => (float)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(ulong), typeof(double))]
		public class TestCast_ulong_double : ValueCast<ulong, double>
		{
			protected override double Compute(ExecutionContext context) => (double)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(ulong), typeof(decimal))]
		public class TestCast_ulong_decimal : ValueCast<ulong, decimal>
		{
			protected override decimal Compute(ExecutionContext context) => (decimal)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(sbyte), typeof(byte))]
		public class TestCast_sbyte_byte : ValueCast<sbyte, byte>
		{
			protected override byte Compute(ExecutionContext context) => (byte)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(sbyte), typeof(ushort))]
		public class TestCast_sbyte_ushort : ValueCast<sbyte, ushort>
		{
			protected override ushort Compute(ExecutionContext context) => (ushort)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(sbyte), typeof(uint))]
		public class TestCast_sbyte_uint : ValueCast<sbyte, uint>
		{
			protected override uint Compute(ExecutionContext context) => (uint)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(sbyte), typeof(ulong))]
		public class TestCast_sbyte_ulong : ValueCast<sbyte, ulong>
		{
			protected override ulong Compute(ExecutionContext context) => (ulong)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(sbyte), typeof(sbyte))]
		public class TestCast_sbyte_sbyte : ValueCast<sbyte, sbyte>
		{
			protected override sbyte Compute(ExecutionContext context) => (sbyte)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(sbyte), typeof(short))]
		public class TestCast_sbyte_short : ValueCast<sbyte, short>
		{
			protected override short Compute(ExecutionContext context) => (short)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(sbyte), typeof(int))]
		public class TestCast_sbyte_int : ValueCast<sbyte, int>
		{
			protected override int Compute(ExecutionContext context) => (int)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(sbyte), typeof(long))]
		public class TestCast_sbyte_long : ValueCast<sbyte, long>
		{
			protected override long Compute(ExecutionContext context) => (long)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(sbyte), typeof(float))]
		public class TestCast_sbyte_float : ValueCast<sbyte, float>
		{
			protected override float Compute(ExecutionContext context) => (float)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(sbyte), typeof(double))]
		public class TestCast_sbyte_double : ValueCast<sbyte, double>
		{
			protected override double Compute(ExecutionContext context) => (double)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(sbyte), typeof(decimal))]
		public class TestCast_sbyte_decimal : ValueCast<sbyte, decimal>
		{
			protected override decimal Compute(ExecutionContext context) => (decimal)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(short), typeof(byte))]
		public class TestCast_short_byte : ValueCast<short, byte>
		{
			protected override byte Compute(ExecutionContext context) => (byte)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(short), typeof(ushort))]
		public class TestCast_short_ushort : ValueCast<short, ushort>
		{
			protected override ushort Compute(ExecutionContext context) => (ushort)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(short), typeof(uint))]
		public class TestCast_short_uint : ValueCast<short, uint>
		{
			protected override uint Compute(ExecutionContext context) => (uint)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(short), typeof(ulong))]
		public class TestCast_short_ulong : ValueCast<short, ulong>
		{
			protected override ulong Compute(ExecutionContext context) => (ulong)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(short), typeof(sbyte))]
		public class TestCast_short_sbyte : ValueCast<short, sbyte>
		{
			protected override sbyte Compute(ExecutionContext context) => (sbyte)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(short), typeof(short))]
		public class TestCast_short_short : ValueCast<short, short>
		{
			protected override short Compute(ExecutionContext context) => (short)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(short), typeof(int))]
		public class TestCast_short_int : ValueCast<short, int>
		{
			protected override int Compute(ExecutionContext context) => (int)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(short), typeof(long))]
		public class TestCast_short_long : ValueCast<short, long>
		{
			protected override long Compute(ExecutionContext context) => (long)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(short), typeof(float))]
		public class TestCast_short_float : ValueCast<short, float>
		{
			protected override float Compute(ExecutionContext context) => (float)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(short), typeof(double))]
		public class TestCast_short_double : ValueCast<short, double>
		{
			protected override double Compute(ExecutionContext context) => (double)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(short), typeof(decimal))]
		public class TestCast_short_decimal : ValueCast<short, decimal>
		{
			protected override decimal Compute(ExecutionContext context) => (decimal)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(int), typeof(byte))]
		public class TestCast_int_byte : ValueCast<int, byte>
		{
			protected override byte Compute(ExecutionContext context) => (byte)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(int), typeof(ushort))]
		public class TestCast_int_ushort : ValueCast<int, ushort>
		{
			protected override ushort Compute(ExecutionContext context) => (ushort)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(int), typeof(uint))]
		public class TestCast_int_uint : ValueCast<int, uint>
		{
			protected override uint Compute(ExecutionContext context) => (uint)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(int), typeof(ulong))]
		public class TestCast_int_ulong : ValueCast<int, ulong>
		{
			protected override ulong Compute(ExecutionContext context) => (ulong)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(int), typeof(sbyte))]
		public class TestCast_int_sbyte : ValueCast<int, sbyte>
		{
			protected override sbyte Compute(ExecutionContext context) => (sbyte)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(int), typeof(short))]
		public class TestCast_int_short : ValueCast<int, short>
		{
			protected override short Compute(ExecutionContext context) => (short)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(int), typeof(int))]
		public class TestCast_int_int : ValueCast<int, int>
		{
			protected override int Compute(ExecutionContext context) => (int)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(int), typeof(long))]
		public class TestCast_int_long : ValueCast<int, long>
		{
			protected override long Compute(ExecutionContext context) => (long)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(int), typeof(float))]
		public class TestCast_int_float : ValueCast<int, float>
		{
			protected override float Compute(ExecutionContext context) => (float)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(int), typeof(double))]
		public class TestCast_int_double : ValueCast<int, double>
		{
			protected override double Compute(ExecutionContext context) => (double)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(int), typeof(decimal))]
		public class TestCast_int_decimal : ValueCast<int, decimal>
		{
			protected override decimal Compute(ExecutionContext context) => (decimal)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(long), typeof(byte))]
		public class TestCast_long_byte : ValueCast<long, byte>
		{
			protected override byte Compute(ExecutionContext context) => (byte)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(long), typeof(ushort))]
		public class TestCast_long_ushort : ValueCast<long, ushort>
		{
			protected override ushort Compute(ExecutionContext context) => (ushort)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(long), typeof(uint))]
		public class TestCast_long_uint : ValueCast<long, uint>
		{
			protected override uint Compute(ExecutionContext context) => (uint)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(long), typeof(ulong))]
		public class TestCast_long_ulong : ValueCast<long, ulong>
		{
			protected override ulong Compute(ExecutionContext context) => (ulong)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(long), typeof(sbyte))]
		public class TestCast_long_sbyte : ValueCast<long, sbyte>
		{
			protected override sbyte Compute(ExecutionContext context) => (sbyte)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(long), typeof(short))]
		public class TestCast_long_short : ValueCast<long, short>
		{
			protected override short Compute(ExecutionContext context) => (short)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(long), typeof(int))]
		public class TestCast_long_int : ValueCast<long, int>
		{
			protected override int Compute(ExecutionContext context) => (int)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(long), typeof(long))]
		public class TestCast_long_long : ValueCast<long, long>
		{
			protected override long Compute(ExecutionContext context) => (long)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(long), typeof(float))]
		public class TestCast_long_float : ValueCast<long, float>
		{
			protected override float Compute(ExecutionContext context) => (float)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(long), typeof(double))]
		public class TestCast_long_double : ValueCast<long, double>
		{
			protected override double Compute(ExecutionContext context) => (double)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(long), typeof(decimal))]
		public class TestCast_long_decimal : ValueCast<long, decimal>
		{
			protected override decimal Compute(ExecutionContext context) => (decimal)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(float), typeof(byte))]
		public class TestCast_float_byte : ValueCast<float, byte>
		{
			protected override byte Compute(ExecutionContext context) => (byte)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(float), typeof(ushort))]
		public class TestCast_float_ushort : ValueCast<float, ushort>
		{
			protected override ushort Compute(ExecutionContext context) => (ushort)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(float), typeof(uint))]
		public class TestCast_float_uint : ValueCast<float, uint>
		{
			protected override uint Compute(ExecutionContext context) => (uint)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(float), typeof(ulong))]
		public class TestCast_float_ulong : ValueCast<float, ulong>
		{
			protected override ulong Compute(ExecutionContext context) => (ulong)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(float), typeof(sbyte))]
		public class TestCast_float_sbyte : ValueCast<float, sbyte>
		{
			protected override sbyte Compute(ExecutionContext context) => (sbyte)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(float), typeof(short))]
		public class TestCast_float_short : ValueCast<float, short>
		{
			protected override short Compute(ExecutionContext context) => (short)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(float), typeof(int))]
		public class TestCast_float_int : ValueCast<float, int>
		{
			protected override int Compute(ExecutionContext context) => (int)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(float), typeof(long))]
		public class TestCast_float_long : ValueCast<float, long>
		{
			protected override long Compute(ExecutionContext context) => (long)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(float), typeof(float))]
		public class TestCast_float_float : ValueCast<float, float>
		{
			protected override float Compute(ExecutionContext context) => (float)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(float), typeof(double))]
		public class TestCast_float_double : ValueCast<float, double>
		{
			protected override double Compute(ExecutionContext context) => (double)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(float), typeof(decimal))]
		public class TestCast_float_decimal : ValueCast<float, decimal>
		{
			protected override decimal Compute(ExecutionContext context) => (decimal)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(double), typeof(byte))]
		public class TestCast_double_byte : ValueCast<double, byte>
		{
			protected override byte Compute(ExecutionContext context) => (byte)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(double), typeof(ushort))]
		public class TestCast_double_ushort : ValueCast<double, ushort>
		{
			protected override ushort Compute(ExecutionContext context) => (ushort)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(double), typeof(uint))]
		public class TestCast_double_uint : ValueCast<double, uint>
		{
			protected override uint Compute(ExecutionContext context) => (uint)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(double), typeof(ulong))]
		public class TestCast_double_ulong : ValueCast<double, ulong>
		{
			protected override ulong Compute(ExecutionContext context) => (ulong)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(double), typeof(sbyte))]
		public class TestCast_double_sbyte : ValueCast<double, sbyte>
		{
			protected override sbyte Compute(ExecutionContext context) => (sbyte)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(double), typeof(short))]
		public class TestCast_double_short : ValueCast<double, short>
		{
			protected override short Compute(ExecutionContext context) => (short)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(double), typeof(int))]
		public class TestCast_double_int : ValueCast<double, int>
		{
			protected override int Compute(ExecutionContext context) => (int)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(double), typeof(long))]
		public class TestCast_double_long : ValueCast<double, long>
		{
			protected override long Compute(ExecutionContext context) => (long)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(double), typeof(float))]
		public class TestCast_double_float : ValueCast<double, float>
		{
			protected override float Compute(ExecutionContext context) => (float)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(double), typeof(double))]
		public class TestCast_double_double : ValueCast<double, double>
		{
			protected override double Compute(ExecutionContext context) => (double)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(double), typeof(decimal))]
		public class TestCast_double_decimal : ValueCast<double, decimal>
		{
			protected override decimal Compute(ExecutionContext context) => (decimal)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(decimal), typeof(byte))]
		public class TestCast_decimal_byte : ValueCast<decimal, byte>
		{
			protected override byte Compute(ExecutionContext context) => (byte)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(decimal), typeof(ushort))]
		public class TestCast_decimal_ushort : ValueCast<decimal, ushort>
		{
			protected override ushort Compute(ExecutionContext context) => (ushort)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(decimal), typeof(uint))]
		public class TestCast_decimal_uint : ValueCast<decimal, uint>
		{
			protected override uint Compute(ExecutionContext context) => (uint)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(decimal), typeof(ulong))]
		public class TestCast_decimal_ulong : ValueCast<decimal, ulong>
		{
			protected override ulong Compute(ExecutionContext context) => (ulong)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(decimal), typeof(sbyte))]
		public class TestCast_decimal_sbyte : ValueCast<decimal, sbyte>
		{
			protected override sbyte Compute(ExecutionContext context) => (sbyte)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(decimal), typeof(short))]
		public class TestCast_decimal_short : ValueCast<decimal, short>
		{
			protected override short Compute(ExecutionContext context) => (short)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(decimal), typeof(int))]
		public class TestCast_decimal_int : ValueCast<decimal, int>
		{
			protected override int Compute(ExecutionContext context) => (int)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(decimal), typeof(long))]
		public class TestCast_decimal_long : ValueCast<decimal, long>
		{
			protected override long Compute(ExecutionContext context) => (long)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(decimal), typeof(float))]
		public class TestCast_decimal_float : ValueCast<decimal, float>
		{
			protected override float Compute(ExecutionContext context) => (float)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(decimal), typeof(double))]
		public class TestCast_decimal_double : ValueCast<decimal, double>
		{
			protected override double Compute(ExecutionContext context) => (double)Input.ReadValue(context);
		}

		
		[ValueCast(typeof(decimal), typeof(decimal))]
		public class TestCast_decimal_decimal : ValueCast<decimal, decimal>
		{
			protected override decimal Compute(ExecutionContext context) => (decimal)Input.ReadValue(context);
		}

		}