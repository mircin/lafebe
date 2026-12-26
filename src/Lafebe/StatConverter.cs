using System;

namespace Lafebe
{
    /// <summary>Brings the numbers of a game to the 0-100 scale of the engine.</summary>
    public static class StatConverter
    {
        /// <summary>
        /// Where a stat stands in its own range, as 0-100, rounded to the nearest whole number (a half goes up).
        /// </summary>
        /// <param name="value">The stat.</param>
        /// <param name="min">The lowest value it can have; may be negative.</param>
        /// <param name="max">The highest value it can have.</param>
        /// <param name="inverted">
        /// True if the stat means the opposite of what is wanted, such as patience for anger: the lowest value then gives 100.
        /// </param>
        /// <exception cref="ArgumentException">The range is empty or upside down.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The value is outside the range.</exception>
        public static int ToPercent(int value, int min, int max, bool inverted = false)
        {
            if (min >= max)
                throw new ArgumentException($"The range {min} to {max} is empty.", nameof(max));
            if (value < min || value > max)
                throw new ArgumentOutOfRangeException(nameof(value), value, $"Value must be between {min} and {max}.");

            // The range of an int does not fit into an int.
            long range = (long)max - min;
            long part = inverted ? (long)max - value : (long)value - min;
            return (int)((part * 200 + range) / (range * 2));
        }
    }
}
