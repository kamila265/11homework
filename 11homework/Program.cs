using System;

namespace Exercise14_2
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class DeveloperInfoAttribute : Attribute
    {
        public string DeveloperName { get; }
        public string DevelopmentDate { get; }

        public DeveloperInfoAttribute(string developerName, string developmentDate)
        {
            DeveloperName = developerName;
            DevelopmentDate = developmentDate;
        }
    }

    [DeveloperInfo("Иван Петров", "2023-10-15")]
    [DeveloperInfo("Мария Сидорова", "2023-10-20")]
    public class RationalNumber
    {
        private int _numerator;
        private int _denominator;

        public RationalNumber(int numerator, int denominator)
        {
            if (denominator == 0) throw new DivideByZeroException();
            _numerator = numerator;
            _denominator = denominator;
        }

        public int Numerator => _numerator;
        public int Denominator => _denominator;

        public static bool operator ==(RationalNumber a, RationalNumber b) =>
            a._numerator * b._denominator == b._numerator * a._denominator;

        public static bool operator !=(RationalNumber a, RationalNumber b) => !(a == b);

        public override bool Equals(object obj) =>
            obj is RationalNumber r && this == r;

        public override int GetHashCode() =>
            (_numerator / _denominator).GetHashCode();

        public static bool operator <(RationalNumber a, RationalNumber b) =>
            a._numerator * b._denominator < b._numerator * a._denominator;

        public static bool operator >(RationalNumber a, RationalNumber b) =>
            a._numerator * b._denominator > b._numerator * a._denominator;

        public static bool operator <=(RationalNumber a, RationalNumber b) => a < b || a == b;
        public static bool operator >=(RationalNumber a, RationalNumber b) => a > b || a == b;

        public static RationalNumber operator +(RationalNumber a, RationalNumber b) =>
            new RationalNumber(a._numerator * b._denominator + b._numerator * a._denominator,
                               a._denominator * b._denominator);

        public static RationalNumber operator -(RationalNumber a, RationalNumber b) =>
            new RationalNumber(a._numerator * b._denominator - b._numerator * a._denominator,
                               a._denominator * b._denominator);

        public static RationalNumber operator *(RationalNumber a, RationalNumber b) =>
            new RationalNumber(a._numerator * b._numerator, a._denominator * b._denominator);

        public static RationalNumber operator /(RationalNumber a, RationalNumber b)
        {
            if (b._numerator == 0) throw new DivideByZeroException();
            return new RationalNumber(a._numerator * b._denominator, a._denominator * b._numerator);
        }

        public static RationalNumber operator %(RationalNumber a, RationalNumber b)
        {
            RationalNumber division = a / b;
            int intPart = division._numerator / division._denominator;
            return a - b * new RationalNumber(intPart, 1);
        }

        public static RationalNumber operator ++(RationalNumber a) =>
            new RationalNumber(a._numerator + a._denominator, a._denominator);

        public static RationalNumber operator --(RationalNumber a) =>
            new RationalNumber(a._numerator - a._denominator, a._denominator);

        public static implicit operator float(RationalNumber r) =>
            (float)r._numerator / r._denominator;

        public static implicit operator int(RationalNumber r) =>
            r._numerator / r._denominator;

        public static explicit operator RationalNumber(float f)
        {
            int denominator = 1000000;
            return new RationalNumber((int)(f * denominator), denominator);
        }

        public static explicit operator RationalNumber(int i) =>
            new RationalNumber(i, 1);

        public override string ToString() => $"{_numerator}/{_denominator}";
    }

    class Program
    {
        static void Main(string[] args)
        {
            RationalNumber r1 = new RationalNumber(1, 2);
            RationalNumber r2 = new RationalNumber(1, 3);

            Console.WriteLine($"{r1} + {r2} = {r1 + r2}");
            Console.WriteLine($"{r1} == {r2}: {r1 == r2}");
            Console.WriteLine($"{r1} < {r2}: {r1 < r2}");
            Console.WriteLine($"float: {(float)r1}, int: {(int)new RationalNumber(5, 2)}");
            Console.WriteLine($"++r1: {++r1}");

            Type type = typeof(RationalNumber);
            foreach (DeveloperInfoAttribute attr in type.GetCustomAttributes(typeof(DeveloperInfoAttribute), false))
                Console.WriteLine($"{attr.DeveloperName} | {attr.DevelopmentDate}");
        }
    }
}