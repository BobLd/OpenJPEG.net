using System.Buffers;

namespace OpenJpeg.Internal
{
    /// <summary>
    /// Process-wide ArrayPools tuned for the multi-MB buffers JPX decoding rents
    /// repeatedly. ArrayPool&lt;T&gt;.Shared aggressively limits per-bucket caching
    /// for large arrays (often 1-2 buffers per core for 1MB+), which causes
    /// Rent() to fall back to AllocateUninitializedArray under sustained load
    /// (e.g. PdfPig decoding many pages back-to-back). A dedicated pool with a
    /// higher maxArraysPerBucket keeps reuse hot.
    /// </summary>
    /// <remarks>
    /// Critical: a buffer rented from one of these pools MUST be returned to the
    /// same pool instance. Pool instances are independent.
    /// </remarks>
    internal static class Pools
    {
        // 1 << 28 ints (~1 GB) is well above any single-tile buffer we'll see
        // in practice; 16 buffers per bucket per core gives ample headroom for
        // sequential decodes of similar-sized images.
        private const int MaxArrayLength = 1 << 28;
        private const int MaxArraysPerBucket = 16;

        public static readonly ArrayPool<int> Int =
            ArrayPool<int>.Create(MaxArrayLength, MaxArraysPerBucket);

        public static readonly ArrayPool<float> Float =
            ArrayPool<float>.Create(MaxArrayLength, MaxArraysPerBucket);
    }
}
