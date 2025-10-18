using System;
using System.Collections.Generic;
using System.Drawing;
using NewtonFractal.MathTypes;

namespace NewtonFractal.Rendering
{
    /// <summary>
    /// Generates Newton fractal bitmaps for a given polynomial.
    /// The caller is responsible for disposing the returned Bitmap.
    /// </summary>
    public class FractalGenerator
    {
        private readonly Polynomial _polynomial;
        private readonly Polynomial _derivative;
        private readonly ColorPalette _palette;

        public FractalGenerator(Polynomial polynomial, ColorPalette palette = null)
        {
            _polynomial = polynomial ?? throw new ArgumentNullException(nameof(polynomial));
            _derivative = _polynomial.Derivative();
            _palette = palette ?? new ColorPalette();
        }

        public Bitmap Generate(
            int width,
            int height,
            double xMin, double xMax,
            double yMin, double yMax,
            int maxIterations = 60,
            double tolerance = 1e-6,
            double rootMatchTolerance = 1e-3)
        {
            if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0) throw new ArgumentOutOfRangeException(nameof(height));

            var bitmap = new Bitmap(width, height);
            double xStep = (xMax - xMin) / (width - 1);
            double yStep = (yMax - yMin) / (height - 1);

            var roots = new List<ComplexNumber>();

            for (int yPixel = 0; yPixel < height; yPixel++)
            {
                double y = yMin + yPixel * yStep;
                for (int xPixel = 0; xPixel < width; xPixel++)
                {
                    double x = xMin + xPixel * xStep;
                    var z = new ComplexNumber(x, y);

                    int iterationsUsed = PerformNewtonIteration(ref z, maxIterations, tolerance);
                    int rootIndex = FindOrAddRoot(roots, z, rootMatchTolerance);
                    var color = _palette.GetShadedColor(rootIndex, iterationsUsed, maxIterations);
                    bitmap.SetPixel(xPixel, yPixel, color);
                }
            }

            return bitmap;
        }

        private int PerformNewtonIteration(ref ComplexNumber z, int maxIterations, double tolerance)
        {
            for (int iteration = 0; iteration < maxIterations; iteration++)
            {
                var polynomialValue = _polynomial.Evaluate(z);
                var derivativeValue = _derivative.Evaluate(z);

                double denominator = derivativeValue.Real * derivativeValue.Real + derivativeValue.Imaginary * derivativeValue.Imaginary;
                if (denominator < 1e-14) return iteration;

                var quotient = polynomialValue.Divide(derivativeValue);
                z = z.Subtract(quotient);

                if (quotient.MagnitudeSquared() < tolerance * tolerance)
                    return iteration + 1;
            }
            return maxIterations;
        }

        private int FindOrAddRoot(List<ComplexNumber> roots, ComplexNumber candidate, double matchTolerance)
        {
            double matchToleranceSquared = matchTolerance * matchTolerance;
            for (int i = 0; i < roots.Count; i++)
            {
                var root = roots[i];
                double deltaX = root.Real - candidate.Real;
                double deltaY = root.Imaginary - candidate.Imaginary;
                if (deltaX * deltaX + deltaY * deltaY <= matchToleranceSquared) return i;
            }
            roots.Add(candidate);
            return roots.Count - 1;
        }
    }
}
