// CliOptions.cs
using System.Collections.Generic;

namespace NewtonFractal
{
    /// <summary>
    /// Simple container for CLI options with public constructor and default values.
    /// </summary>
    public class CliOptions
    {
        // image
        public int Width { get; set; } = 800;
        public int Height { get; set; } = 600;

        // world rectangle
        public double XMin { get; set; } = -2.0;
        public double XMax { get; set; } = 2.0;
        public double YMin { get; set; } = -1.5;
        public double YMax { get; set; } = 1.5;

        // output & polynomial
        public string OutputPath { get; set; } = "out.png";
        public List<double> Coefficients { get; set; } = new List<double> { 1.0, 0.0, 0.0, 1.0 }; // default x^3 + 1

        // algorithm
        public int MaxIterations { get; set; } = 60;
        public double Tolerance { get; set; } = 1e-6;
        public double RootMatchTolerance { get; set; } = 1e-3;

        // public default ctor so parsers/factories can instantiate
        public CliOptions() { }
    }
}
