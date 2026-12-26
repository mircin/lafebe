using System.Collections.Generic;

namespace Lafebe
{
    /// <summary>
    /// SplitMix64: the same seed gives the same numbers on every machine and .NET version,
    /// which System.Random does not promise.
    /// </summary>
    internal sealed class SeededRandom
    {
        private ulong _state;

        public SeededRandom(int seed) : this(unchecked((ulong)seed))
        {
        }

        private SeededRandom(ulong state)
        {
            _state = state;
        }

        /// <summary>Everything that decides the numbers to come.</summary>
        public ulong State => _state;

        /// <summary>Goes on where the one with this <see cref="State"/> stopped.</summary>
        public static SeededRandom Resume(ulong state) => new SeededRandom(state);

        /// <summary>True in about <paramref name="part"/> of <paramref name="whole"/> calls; never when the part is 0.</summary>
        public bool Chance(int part, int whole)
        {
            return Below(whole) < part;
        }

        /// <summary>Puts the items in a random order (Fisher-Yates).</summary>
        public void Shuffle<T>(List<T> items)
        {
            for (int last = items.Count - 1; last > 0; last--)
            {
                int picked = Below(last + 1);
                (items[last], items[picked]) = (items[picked], items[last]);
            }
        }

        private int Below(int limit)
        {
            return (int)(Next() % (ulong)limit);
        }

        private ulong Next()
        {
            unchecked
            {
                _state += 0x9E3779B97F4A7C15UL;
                ulong mixed = _state;
                mixed = (mixed ^ (mixed >> 30)) * 0xBF58476D1CE4E5B9UL;
                mixed = (mixed ^ (mixed >> 27)) * 0x94D049BB133111EBUL;
                return mixed ^ (mixed >> 31);
            }
        }
    }
}
