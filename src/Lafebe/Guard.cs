using System;

namespace Lafebe
{
    internal static class Guard
    {
        public static int Percent(int value, string name)
        {
            if (value < 0 || value > 100)
                throw new ArgumentOutOfRangeException(name, value, "Value must be between 0 and 100.");
            return value;
        }
    }
}
