using System;

namespace NewtonFractal.MathTypes
{
    /// <summary>
    /// Lightweight complex number type with common operations.
    /// All operations return new instances (immutable-style usage).
    /// </summary>
    public class ComplexNumber
    {
        public double Real { get; set; }
        public double Imaginary { get; set; }

        public ComplexNumber() { }

        public ComplexNumber(double real, double imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }

        public static readonly ComplexNumber Zero = new ComplexNumber(0.0, 0.0);

        public ComplexNumber Add(ComplexNumber other) =>
            new ComplexNumber(Real + other.Real, Imaginary + other.Imaginary);

        public ComplexNumber Subtract(ComplexNumber other) =>
            new ComplexNumber(Real - other.Real, Imaginary - other.Imaginary);

        public ComplexNumber Multiply(ComplexNumber other) =>
            new ComplexNumber(
                Real * other.Real - Imaginary * other.Imaginary,
                Real * other.Imaginary + Imaginary * other.Real
            );

        public ComplexNumber Divide(ComplexNumber other)
        {
            double denom = other.Real * other.Real + other.Imaginary * other.Imaginary;
            if (denom == 0.0) return new ComplexNumber(double.NaN, double.NaN);
            var conj = new ComplexNumber(other.Real, -other.Imaginary);
            var num = this.Multiply(conj);
            return new ComplexNumber(num.Real / denom, num.Imaginary / denom);
        }

        public double MagnitudeSquared() => Real * Real + Imaginary * Imaginary;

        public double Magnitude() => Math.Sqrt(MagnitudeSquared());

        public override string ToString()
        {
            return $"({Real:G4}{(Imaginary >= 0 ? "+" : "")}{Imaginary:G4}i)";
        }
    }
}
