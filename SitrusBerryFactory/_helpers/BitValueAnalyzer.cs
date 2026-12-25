using System;
using System.Collections.Generic;
using System.Reflection;

namespace SitrusBerryFactory._helpers
{
    public sealed class BitThreshold
    {
        public int StartBit { get; }
        public int BitLength { get; }

        public BitThreshold(int startBit, int bitLength)
        {
            StartBit = startBit;
            BitLength = bitLength;
        }
    }

    public static class BitValueAnalyzer
    {
        public static int GetBitValue(
            this byte[] source,
            int offset,
            int byteLength,
            BitThreshold threshold)
        {
            var packed = source.ReadAsInt(
                offset,
                byteLength,
                isLittleEndian: false);

            var mask = (1 << threshold.BitLength) - 1;
            return (packed >> threshold.StartBit) & mask;
        }

        public static void SetBitValue(
            this byte[] source,
            int offset,
            int byteLength,
            BitThreshold threshold,
            int value)
        {
            var packed = source.ReadAsInt(
                offset,
                byteLength,
                isLittleEndian: false);

            var originalMask = (1 << threshold.BitLength) - 1;
            var shiftedMask = originalMask << threshold.StartBit;

            // Clear target bits and apply the new value
            packed = (packed & ~shiftedMask)
                       | ((value & originalMask) << threshold.StartBit);

            source.WriteInt(
                offset,
                byteLength,
                packed,
                isLittleEndian: false);
        }
    }
}
