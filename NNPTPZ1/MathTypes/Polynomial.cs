// Polynomial.cs
using System;
using System.Collections.Generic;
using System.Linq;

namespace NewtonFractal.MathTypes
{
    /// <summary>
    /// Polynomial with complex coefficients.
    /// Coefficients: index = power (0 = constant term).
    /// </summary>
    public class Polynomial
    {
        public List<ComplexNumber> Coefficients { get; }

        public Polynomial() => Coefficients = new List<ComplexNumber>();

        public Polynomial Derivative()
        {
            var derivativePolynomial = new Polynomial();
            for (int power = 1; power < Coefficients.Count; power++)
            {
                var derivativeCoefficient = Coefficients[power].Multiply(new ComplexNumber(power, 0));
                derivativePolynomial.Coefficients.Add(derivativeCoefficient);
            }
            return derivativePolynomial;
        }

        public ComplexNumber Evaluate(ComplexNumber input)
        {
            if (Coefficients.Count == 0) return ComplexNumber.Zero;
            // Horner's method
            ComplexNumber evaluationResult = Coefficients[Coefficients.Count - 1];
            for (int power = Coefficients.Count - 2; power >= 0; power--)
            {
                evaluationResult = evaluationResult.Multiply(input).Add(Coefficients[power]);
            }
            return evaluationResult;
        }

        public override string ToString()
        {
            if (Coefficients.Count == 0) return "0";
            var polynomialTerms = new List<string>();
            for (int power = Coefficients.Count - 1; power >= 0; power--)
            {
                var coefficient = Coefficients[power];
                polynomialTerms.Add(power == 0 ? $"{coefficient}" : power == 1 ? $"{coefficient}*x" : $"{coefficient}*x^{power}");
            }
            return string.Join(" + ", polynomialTerms);
        }

        /// <summary>
        /// Parse a comma-separated list of real coefficients a0,a1,a2,...
        /// Non-parsable tokens are treated as zero.
        /// </summary>
        public static Polynomial ParseFromCsv(string csv)
        {
            var parsedPolynomial = new Polynomial();
            if (string.IsNullOrWhiteSpace(csv)) return parsedPolynomial;
            var tokens = csv.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var token in tokens.Select(s => s.Trim()))
            {
                if (double.TryParse(token, out var realPart))
                    parsedPolynomial.Coefficients.Add(new ComplexNumber(realPart, 0));
                else
                    parsedPolynomial.Coefficients.Add(ComplexNumber.Zero);
            }
            return parsedPolynomial;
        }
    }
}
