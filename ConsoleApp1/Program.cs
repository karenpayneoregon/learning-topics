using System.Globalization;
using System.Numerics;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(NumberBaseHelper<decimal>.IsEvenInteger(2.5m));
            Console.WriteLine(NumberBaseHelper<decimal>.IsEvenInteger(3.10m));
            Console.ReadLine();
        }
    }
    public static class NumberBaseHelper<TSelf>
        where TSelf : INumberBase<TSelf>
    {
        public static TSelf One => TSelf.One;

        public static int Radix => TSelf.Radix;

        public static TSelf Zero => TSelf.Zero;

        public static TSelf Abs(TSelf value) => TSelf.Abs(value);

        public static TSelf CreateChecked<TOther>(TOther value)
            where TOther : INumberBase<TOther> => TSelf.CreateChecked(value);

        public static TSelf CreateSaturating<TOther>(TOther value)
            where TOther : INumberBase<TOther> => TSelf.CreateSaturating(value);

        public static TSelf CreateTruncating<TOther>(TOther value)
            where TOther : INumberBase<TOther> => TSelf.CreateTruncating(value);

        public static bool IsCanonical(TSelf value) => TSelf.IsCanonical(value);

        public static bool IsComplexNumber(TSelf value) => TSelf.IsComplexNumber(value);

        public static bool IsEvenInteger(TSelf value) => TSelf.IsEvenInteger(value);

        public static bool IsFinite(TSelf value) => TSelf.IsFinite(value);

        public static bool IsImaginaryNumber(TSelf value) => TSelf.IsImaginaryNumber(value);

        public static bool IsInfinity(TSelf value) => TSelf.IsInfinity(value);

        public static bool IsInteger(TSelf value) => TSelf.IsInteger(value);

        public static bool IsNaN(TSelf value) => TSelf.IsNaN(value);

        public static bool IsNegative(TSelf value) => TSelf.IsNegative(value);

        public static bool IsNegativeInfinity(TSelf value) => TSelf.IsNegativeInfinity(value);

        public static bool IsNormal(TSelf value) => TSelf.IsNormal(value);

        public static bool IsOddInteger(TSelf value) => TSelf.IsOddInteger(value);

        public static bool IsPositive(TSelf value) => TSelf.IsPositive(value);

        public static bool IsPositiveInfinity(TSelf value) => TSelf.IsPositiveInfinity(value);

        public static bool IsRealNumber(TSelf value) => TSelf.IsRealNumber(value);

        public static bool IsSubnormal(TSelf value) => TSelf.IsSubnormal(value);

        public static bool IsZero(TSelf value) => TSelf.IsZero(value);

        public static TSelf MaxMagnitude(TSelf x, TSelf y) => TSelf.MaxMagnitude(x, y);

        public static TSelf MaxMagnitudeNumber(TSelf x, TSelf y) => TSelf.MaxMagnitudeNumber(x, y);

        public static TSelf MinMagnitude(TSelf x, TSelf y) => TSelf.MinMagnitude(x, y);

        public static TSelf MinMagnitudeNumber(TSelf x, TSelf y) => TSelf.MinMagnitudeNumber(x, y);

        public static TSelf Parse(string s, NumberStyles style, IFormatProvider provider) => TSelf.Parse(s, style, provider);

        public static TSelf Parse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider provider) => TSelf.Parse(s, style, provider);

        public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out TSelf result) => TSelf.TryParse(s, style, provider, out result);

        public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider provider, out TSelf result) => TSelf.TryParse(s, style, provider, out result);

        public static bool TryParsePartial(string s, NumberStyles style, IFormatProvider provider, out TSelf result, out int charsConsumed) => TSelf.TryParsePartial(s, style, provider, out result, out charsConsumed);

        public static bool TryParsePartial(ReadOnlySpan<byte> utf8Text, NumberStyles style, IFormatProvider provider, out TSelf result, out int bytesConsumed) => TSelf.TryParsePartial(utf8Text, style, provider, out result, out bytesConsumed);

        public static bool TryParsePartial(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider provider, out TSelf result, out int charsConsumed) => TSelf.TryParsePartial(s, style, provider, out result, out charsConsumed);
    }

    public static class NumberHelper<TSelf>
        where TSelf : INumber<TSelf>
    {
        public static TSelf Clamp(TSelf value, TSelf min, TSelf max) => TSelf.Clamp(value, min, max);

        public static TSelf CopySign(TSelf value, TSelf sign) => TSelf.CopySign(value, sign);

        public static TSelf Max(TSelf x, TSelf y) => TSelf.Max(x, y);

        public static TSelf MaxNumber(TSelf x, TSelf y) => TSelf.MaxNumber(x, y);

        public static TSelf Min(TSelf x, TSelf y) => TSelf.Min(x, y);

        public static TSelf MinNumber(TSelf x, TSelf y) => TSelf.MinNumber(x, y);

        public static int Sign(TSelf value) => TSelf.Sign(value);
    }
}
