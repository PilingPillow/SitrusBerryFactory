using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using SitrusBerryFactory._utilities;

namespace SitrusBerryFactory._helpers
{
    public static class ImageHelper
    {
        private const int LZ77HeaderSize = 4;
        private const byte LZ77HeaderIdentifier = 0x10;
        private const int LZ77UnitSize = 2;
        private const int LZ77MinLength = LZ77UnitSize + 1;
        private const int LZ77MaxLength = LZ77MinLength + ((1 << LZ77UnitLength) - 1);
        private const int LZ77MinDistance = 2;
        private const int LZ77MaxDistance = 1 << LZ77UnitDistance;
        private const int LZ77UnitLength = 4;
        private const int LZ77UnitDistance = 12;

        /// <summary>
        /// Decompress LZ77-compressed data.
        /// </summary>
        public static byte[] DecompressLZ77(byte[] buffer, int offset = 0)
        {
            // Read the header
            var header = IoHelper.ReadAsInt(buffer, offset, LZ77HeaderSize);
            // The first byte is the header identifier
            // The remaining three bytes store the decompressed size
            int decompressedSize = header >> BinaryConstant.BitsPerByte;

            // Allocate the output buffer
            var result = new byte[decompressedSize];
            // Current output position
            int dstPos = 0;
            // Current input position
            int srcPos = offset + LZ77HeaderSize;

            while (dstPos < decompressedSize)
            {
                // Read the flag byte
                // It describes the next eight items
                int flagByte = (int)buffer[srcPos++];

                // Process bits from left to right
                for (int i = 0; i < BinaryConstant.BitsPerByte; i++)
                {
                    if (dstPos >= decompressedSize) break;
                    bool isCompressed = (flagByte & (1 << (BinaryConstant.BitsPerByte - 1 - i))) != 0;

                    if (isCompressed)
                    {
                        // Read the two-byte match token (big-endian)
                        var value = IoHelper.ReadAsInt(
                            buffer,
                            srcPos,
                            LZ77UnitSize,
                            isLittleEndian: false);
                        srcPos += LZ77UnitSize;

                        // Decode the match length and distance
                        var thresholdLength = new BitThreshold(0, LZ77UnitLength);
                        var thresholdDistance = new BitThreshold(LZ77UnitLength, LZ77UnitDistance);
                        var targetByteArray = new byte[] { (byte)value };
                        int length = BitValueAnalyzer.GetBitValue(
                            targetByteArray, 
                            0,
                            targetByteArray.Length,
                            thresholdLength)
                            + LZ77MinLength;
                        int distance = BitValueAnalyzer.GetBitValue(
                            targetByteArray,
                            0,
                            targetByteArray.Length,
                            thresholdDistance)
                            + 1;

                        // Copy the matched bytes from the output buffer
                        int copyPos = dstPos - distance;
                        for (int j = 0; j < length; j++)
                        {
                            if (dstPos >= decompressedSize) break;
                            result[dstPos++] = result[copyPos++];
                        }
                    }
                    else
                    {
                        // Copy a literal byte.
                        result[dstPos++] = buffer[srcPos++];
                    }
                }
            }

            return result;
        }
    }
}
