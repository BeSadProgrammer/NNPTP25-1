using System;
using System.Drawing;

namespace NewtonFractal.Rendering
{
    /// <summary>
    /// Simple palette + shading helper.
    /// Provides a base palette and a method to get a shaded color
    /// based on root index and iteration count.
    /// </summary>
    public class ColorPalette
    {
        private readonly Color[] _baseColors;

        public ColorPalette(Color[] baseColors = null)
        {
            _baseColors = baseColors ?? new[]
            {
                Color.Red, Color.Blue, Color.Green, Color.Yellow,
                Color.Orange, Color.Fuchsia, Color.Gold, Color.Cyan, Color.Magenta
            };
        }

        public Color GetShadedColor(int rootIndex, int iterations, int maxIterations)
        {
            var baseColor = _baseColors[Math.Abs(rootIndex) % _baseColors.Length];
            double shade = 1.0 - Math.Min(1.0, (double)iterations / Math.Max(1, maxIterations));
            int red = (int)Math.Round(baseColor.R * shade);
            int green = (int)Math.Round(baseColor.G * shade);
            int blue = (int)Math.Round(baseColor.B * shade);
            red = Clamp(red); green = Clamp(green); blue = Clamp(blue);
            return Color.FromArgb(red, green, blue);
        }

        private static int Clamp(int value) => value < 0 ? 0 : value > 255 ? 255 : value;
    }
}
