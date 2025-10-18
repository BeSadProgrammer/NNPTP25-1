using System;
using System.IO;
using NewtonFractal.MathTypes;
using NewtonFractal.Rendering;

namespace NewtonFractal
{
    internal static class Program
    {
        private static int Main(string[] args)
        {
            var options = CliParser.Parse(args);

            // Convert coefficient list to Polynomial
            var polynomial = new Polynomial();
            foreach (var coeff in options.Coefficients)
                polynomial.Coefficients.Add(new ComplexNumber(coeff, 0));

            var palette = new ColorPalette();
            var generator = new FractalGenerator(polynomial, palette);

            Console.WriteLine($"Generating Newton fractal for: {polynomial}");

            using (var bitmap = generator.Generate(
                options.Width,
                options.Height,
                options.XMin, options.XMax,
                options.YMin, options.YMax,
                options.MaxIterations,
                options.Tolerance,
                options.RootMatchTolerance))
            {
                var directory = Path.GetDirectoryName(options.OutputPath);
                if (!string.IsNullOrWhiteSpace(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                bitmap.Save(options.OutputPath);
            }

            Console.WriteLine($"Fractal saved to {options.OutputPath}");
            return 0;
        }
    }
}
