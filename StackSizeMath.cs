using System;

namespace DSPMultiplyStackSize
{
    internal static class StackSizeMath
    {
        public static int MultiplyStackSize(int original, int multiplier)
        {
            // Preserve non-stackable prototypes and prevent integer overflow.
            if (original <= 0) return original;
            return (int)Math.Min(int.MaxValue, (long)original * Math.Max(1, multiplier));
        }
    }
}
