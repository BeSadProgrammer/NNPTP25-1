// CliParser.cs
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace NewtonFractal
{
    public static class CliParser
    {
        // Parses args with best-effort approach. Expected order (some optional):
        // width height xmin xmax ymin ymax output coeffsCsv maxIter tolerance
        public static CliOptions Parse(string[] arguments)
        {
            var cliOptions = new CliOptions();

            if (arguments == null || arguments.Length == 0) return cliOptions;

            TryParseInt(arguments, 0, width => { if (width > 0) cliOptions.Width = width; });
            TryParseInt(arguments, 1, height => { if (height > 0) cliOptions.Height = height; });

            TryParseDouble(arguments, 2, xMin => cliOptions.XMin = xMin);
            TryParseDouble(arguments, 3, xMax => cliOptions.XMax = xMax);
            TryParseDouble(arguments, 4, yMin => cliOptions.YMin = yMin);
            TryParseDouble(arguments, 5, yMax => cliOptions.YMax = yMax);

            if (arguments.Length >= 7 && !string.IsNullOrWhiteSpace(arguments[6]))
                cliOptions.OutputPath = arguments[6];

            // coefficients CSV -> List<double>
            if (arguments.Length >= 8 && !string.IsNullOrWhiteSpace(arguments[7]))
            {
                var coefficientTokens = arguments[7]
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(token => token.Trim());

                var coefficientsList = new List<double>();
                foreach (var token in coefficientTokens)
                {
                    if (double.TryParse(token, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var coefficient))
                        coefficientsList.Add(coefficient);
                    else
                        coefficientsList.Add(0.0);
                }

                if (coefficientsList.Count > 0)
                    cliOptions.Coefficients = coefficientsList;
            }

            TryParseInt(arguments, 8, maxIterations => { if (maxIterations > 0) cliOptions.MaxIterations = maxIterations; });
            TryParseDouble(arguments, 9, tolerance => { if (tolerance > 0) cliOptions.Tolerance = tolerance; });

            // Keep safe defaults if ranges are degenerate
            if (cliOptions.XMax == cliOptions.XMin) cliOptions.XMax = cliOptions.XMin + 4;
            if (cliOptions.YMax == cliOptions.YMin) cliOptions.YMax = cliOptions.YMin + 3;

            return cliOptions;
        }

        private static void TryParseInt(string[] arguments, int index, Action<int> setter)
        {
            if (index < arguments.Length && int.TryParse(arguments[index], out var parsedValue)) setter(parsedValue);
        }

        private static void TryParseDouble(string[] arguments, int index, Action<double> setter)
        {
            if (index < arguments.Length &&
                double.TryParse(arguments[index], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var parsedValue))
            {
                setter(parsedValue);
            }
        }
    }
}
