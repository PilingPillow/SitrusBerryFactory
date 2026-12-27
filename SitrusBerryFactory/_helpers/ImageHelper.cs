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
        private const byte LZ77HeaderMarker = 0x10;
        private const int LZ77UnitSize = 2;
        private const int LZ77MinLength = LZ77UnitSize + 1;
        private const int LZ77MaxLength = LZ77MinLength + ((1 << LZ77UnitLength) - 1);
        private const int LZ77MinDistance = 2;
        private const int LZ77MaxDistance = 1 << LZ77UnitDistance;
        private const int LZ77UnitLength = 4;
        private const int LZ77UnitDistance = 12;

        /// <summary>
        /// Decompress LZ77 compressed data.
        /// </summary>
        public static byte[] DecompressLZ77(this byte[] buffer, int offset = 0)
        {
            // Read the header
            var header = buffer.ReadAsInt(offset, LZ77HeaderSize);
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
                    if (dstPos >= decompressedSize)
                    {
                        break;
                    }

                    bool isCompressed = (flagByte & (1 << (BinaryConstant.BitsPerByte - 1 - i))) != 0;

                    if (isCompressed)
                    {
                        // Decode the match length and distance
                        int length = buffer.GetBitValue(
                            srcPos,
                            LZ77UnitSize,
                            new BitThreshold(LZ77UnitDistance, LZ77UnitLength))
                            + LZ77MinLength;
                        int distance = buffer.GetBitValue(
                            srcPos,
                            LZ77UnitSize,
                            new BitThreshold(0, LZ77UnitDistance))
                            + 1;
                        srcPos += LZ77UnitSize;

                        // Copy the matched bytes from the output buffer
                        int copyPos = dstPos - distance;
                        for (int j = 0; j < length; j++)
                        {
                            if (dstPos >= decompressedSize)
                            {
                                break;
                            }

                            result[dstPos++] = result[copyPos++];
                        }
                    }
                    else
                    {
                        // Copy a literal byte
                        result[dstPos++] = buffer[srcPos++];
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Compress data using LZ77.
        /// </summary>
        public static byte[] CompressLZ77(this byte[] buffer)
        {
            // Destination of the compressed data
            var result = new List<byte>(buffer.Length);

            // Write the header identifier first
            // Follow it with the uncompressed data size (three bytes)
            result.Add(LZ77HeaderMarker);
            for (int i = 0; i < LZ77HeaderSize - 1; i++)
            {
                result.Add((byte)((buffer.Length >> (i * BinaryConstant.BitsPerByte)) & MaskConstant.Byte));
            }

            int currentPos = 0;
            while (currentPos < buffer.Length)
            {
                // Reserve a byte for the flags
                int flagPos = result.Count;
                byte flagValue = 0;
                result.Add(flagValue);

                // Encode up to eight items per flag byte
                for (int i = 0; i < BinaryConstant.BitsPerByte; i++)
                {
                    if (currentPos >= buffer.Length)
                    {
                        break;
                    }

                    // Find the longest match at the current position
                    var (distance, length) = FindLongestMatch(buffer, currentPos);

                    if (length >= LZ77MinLength)
                    {
                        // Set the flag when a match meets the minimum length (3 bytes)
                        flagValue |= (byte)(1 << (BinaryConstant.BitsPerByte - 1 - i));

                        int distanceValue = distance - 1;
                        int lengthValue = length - LZ77MinLength;

                        var tempBuffer = new byte[LZ77UnitSize];
                        tempBuffer.SetBitValue(
                            0,
                            LZ77UnitSize,
                            new BitThreshold(LZ77UnitDistance, LZ77UnitLength),
                            lengthValue);
                        tempBuffer.SetBitValue(
                            0,
                            LZ77UnitSize,
                            new BitThreshold(0, LZ77UnitDistance),
                            distanceValue);
                        result.AddRange(tempBuffer);

                        currentPos += length;
                    }
                    else
                    {
                        // Write a literal byte when no match is found
                        result.Add(buffer[currentPos++]);
                    }
                }

                // Update the reserved flag byte
                result[flagPos] = flagValue;
            }

            // Pad the output to a four-byte boundary
            return result.ToArray().Align();
        }

        /// <summary>
        /// Find the longest match in the buffer.
        /// </summary>
        private static (int Distance, int Length) FindLongestMatch(byte[] buffer, int currentPos)
        {
            // Limit the search to the maximum match distance and length
            int maxDistance = Math.Min(currentPos, LZ77MaxDistance);
            int maxLength = Math.Min(buffer.Length - currentPos, LZ77MaxLength);

            // Skip positions with insufficient history or remaining data
            if (maxDistance < LZ77MinDistance || maxLength < LZ77MinLength)
            {
                return (0, 0);
            }

            int resultDistance = 0;
            int resultLength = 0;

            // Search all valid match distances
            for (int tempDistance = LZ77MinDistance; tempDistance <= maxDistance; tempDistance++)
            {
                // Measure the matching sequence length.
                int tempLength = 0;
                while (tempLength < maxLength
                    && buffer[currentPos - tempDistance + tempLength] == buffer[currentPos + tempLength])
                {
                    tempLength++;
                }

                // Keep the longest match found so far
                if (tempLength > resultLength)
                {
                    resultDistance = tempDistance;
                    resultLength = tempLength;

                    // Stop when the maximum match length is reached
                    if (resultLength == LZ77MaxLength)
                    {
                        break;
                    }
                }
            }

            return (resultDistance, resultLength);
        }

        /// <summary>
        /// Read palette data, decompressing it when necessary.
        /// </summary>
        public static byte[] DecompressPalette(
            this byte[] buffer,
            int offset = 0,
            bool isCompressed = true)
        {
            if (isCompressed)
            {
                return buffer.DecompressLZ77(offset);
            }

            // Needs to calculate the Length
            var paletteData = new byte[ImageConstant.PalColorCount * ImageConstant.BytesPerColor];
            Array.Copy(buffer, offset, paletteData, 0, paletteData.Length);
            return paletteData;
        }

        /// <summary>
        /// Prepare palette data for writing, with optional compression.
        /// </summary>
        public static byte[] CompressPalette(
            this byte[] buffer,
            bool isCompressed = true)
        {
            return isCompressed
                ? buffer.CompressLZ77()
                : buffer;
        }

        /// <summary>
        /// Create a 4bpp indexed bitmap from image and palette data.
        /// </summary>
        public static Bitmap CreateBitmap(
            byte[] imageData,
            byte[] paletteData,
            int width,
            int height,
            bool showBackColor = true)
        {
            var bmp = new Bitmap(width, height, PixelFormat.Format4bppIndexed);

            // Apply the palette first
            bmp.ApplyPalette(paletteData, showBackColor);

            BitmapData bmpData = bmp.LockBits(
                new Rectangle(0, 0, width, height),
                ImageLockMode.WriteOnly,
                PixelFormat.Format4bppIndexed);

            var pixels = new byte[bmpData.Stride * height];
            int dataIndex = 0;

            // Convert the tiled pixel data
            // Pixels are stored in 8x8 tiles
            // Iterate by tile, then by pixel
            for (int yTile = 0; yTile < height; yTile += ImageConstant.TileSize)
            {
                for (int xTile = 0; xTile < width; xTile += ImageConstant.TileSize)
                {
                    for (int yPixel = 0; yPixel < ImageConstant.TileSize; yPixel++)
                    {
                        // Each byte stores two 4bpp pixels
                        for (int xPixel = 0; xPixel < ImageConstant.TileSize; xPixel += ImageConstant.PixelsPerByte)
                        {
                            if (dataIndex >= imageData.Length) break;
                            byte temp = imageData[dataIndex++];

                            // Extract the palette indices from the byte
                            int leftIndex = temp & MaskConstant.Nibble;
                            int rightIndex = (temp >> BinaryConstant.NibbleShift) & MaskConstant.Nibble;

                            // Calculate the destination byte offset
                            int byteIndex = (yTile + yPixel) * bmpData.Stride + ((xTile + xPixel) / ImageConstant.PixelsPerByte);
                            pixels[byteIndex] = (byte)((leftIndex << BinaryConstant.NibbleShift) | rightIndex);
                        }
                    }
                }
            }

            Marshal.Copy(pixels, 0, bmpData.Scan0, pixels.Length);
            bmp.UnlockBits(bmpData);

            return bmp;
        }

        /// <summary>
        /// Only apply a palette to a bitmap.
        /// </summary>
        public static void ApplyPalette(
            this Bitmap bmp,
            byte[] paletteData,
            bool showBackColor = true)
        {
            ColorPalette bmpPalette = bmp.Palette;
            int paletteCount = Math.Min(paletteData.Length / ImageConstant.BytesPerColor, ImageConstant.PalColorCount);

            // Convert 15-bit GBA colors (5 bits per channel) to ARGB
            for (int i = 0; i < paletteCount; i++)
            {
                int byteIndex = i * ImageConstant.BytesPerColor;
                if (byteIndex + 1 >= paletteData.Length)
                {
                    break;
                }

                // Combine the two bytes into a 15-bit color value
                int temp = (paletteData[byteIndex + 1] << BinaryConstant.BitsPerByte) | paletteData[byteIndex];

                // Scale each 5-bit channel to 8 bits
                int r = ((temp & ImageConstant.RedMask) >> ImageConstant.RedShift) * ImageConstant.ColorChannelMulti;
                int g = ((temp & ImageConstant.GreenMask) >> ImageConstant.GreenShift) * ImageConstant.ColorChannelMulti;
                int b = ((temp & ImageConstant.BlueMask) >> ImageConstant.BlueShift) * ImageConstant.ColorChannelMulti;

                // Palette index 0 is the background color
                bmpPalette.Entries[i] = (i == 0 && !showBackColor)
                    ? Color.FromArgb(0, r, g, b)
                    : Color.FromArgb(byte.MaxValue, r, g, b);
            }

            // Fill unused palette entries with black
            for (int i = paletteCount; i < ImageConstant.PalColorCount; i++)
            {
                bmpPalette.Entries[i] = Color.Black;
            }

            // Apply the updated palette to the bitmap
            bmp.Palette = bmpPalette;
        }

        /// <summary>
        /// Extract image and palette data from a bitmap.
        /// </summary>
        public static bool ExtractImageAndPalette(
            this Bitmap bmp,
            int expectedWidth,
            int expectedHeight,
            out byte[] imageData,
            out byte[] paletteData)
        {
            imageData = null;
            paletteData = null;

            if (bmp.Width != expectedWidth || bmp.Height != expectedHeight)
            {
                MessageBox.Show(
                    $"Image size must be {expectedWidth}x{expectedHeight}.",
                    "Invalid Image Size",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            if (bmp.PixelFormat != PixelFormat.Format4bppIndexed)
            {
                MessageBox.Show(
                    "Please use a 4bpp (16-color) indexed image.",
                    "Unsupported Pixel Format",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            // Convert the palette from ARGB to 15-bit RGB
            ColorPalette pal = bmp.Palette;
            paletteData = new byte[ImageConstant.PalColorCount * ImageConstant.BytesPerColor];

            for (int i = 0; i < ImageConstant.PalColorCount; i++)
            {
                Color c = (i < pal.Entries.Length)
                    ? pal.Entries[i]
                    : Color.FromArgb(byte.MaxValue, 0, 0, 0);

                // Convert each 8-bit channel to 5 bits
                int r = c.R / ImageConstant.ColorChannelMulti;
                int g = c.G / ImageConstant.ColorChannelMulti;
                int b = c.B / ImageConstant.ColorChannelMulti;

                // Pack the channels in BGR bit order
                ushort gbaColor = (ushort)(
                    (b << ImageConstant.BlueShift) |
                    (g << ImageConstant.GreenShift) |
                    (r << ImageConstant.RedShift));

                // Write the packed color to the output buffer
                paletteData.WriteInt(
                    i * ImageConstant.BytesPerColor,
                    ImageConstant.BytesPerColor,
                    gbaColor);
            }

            // Convert the 8x8 tiled pixel data
            BitmapData bmpData = bmp.LockBits(
                new Rectangle(0, 0, bmp.Width, bmp.Height),
                ImageLockMode.ReadOnly,
                PixelFormat.Format4bppIndexed);

            var pixels = new byte[bmpData.Stride * bmp.Height];
            Marshal.Copy(bmpData.Scan0, pixels, 0, pixels.Length);
            bmp.UnlockBits(bmpData);

            var imageDataBuffer = new List<byte>();

            // Extract pixels tile by tile
            for (int yTile = 0; yTile < expectedHeight; yTile += ImageConstant.TileSize)
            {
                for (int xTile = 0; xTile < expectedWidth; xTile += ImageConstant.TileSize)
                {
                    for (int yPixel = 0; yPixel < ImageConstant.TileSize; yPixel++)
                    {
                        for (int xPixel = 0; xPixel < ImageConstant.TileSize; xPixel += ImageConstant.PixelsPerByte)
                        {
                            // Get the source byte offset
                            int byteIndex = (yTile + yPixel) * bmpData.Stride + ((xTile + xPixel) / ImageConstant.PixelsPerByte);
                            byte pixelByte = pixels[byteIndex];

                            // Extract the two palette indices
                            int p1 = (pixelByte >> ImageConstant.Bpp4) & MaskConstant.Nibble;
                            int p2 = pixelByte & MaskConstant.Nibble;

                            // The left pixel uses the lower nibble
                            imageDataBuffer.Add((byte)((p2 << BinaryConstant.NibbleShift) | p1));
                        }
                    }
                }
            }

            imageData = imageDataBuffer.ToArray();
            return true;
        }

        /// <summary>
        /// Export an indexed image with all palette entries fully opaque.
        /// </summary>
        public static void ExportIndexedImage(Bitmap bmp, string filePath)
        {
            using (var exportBmp = (Bitmap)bmp.Clone())
            {
                // Make all palette entries fully opaque
                ColorPalette pal = exportBmp.Palette;
                for (int i = 0; i < pal.Entries.Length; i++)
                {
                    Color e = pal.Entries[i];
                    pal.Entries[i] = Color.FromArgb(byte.MaxValue, e.R, e.G, e.B);
                }
                exportBmp.Palette = pal;

                // Select BMP or PNG output
                var ext = Path.ChangeExtension(null, ExtConstant.Bmp);
                var format = Path.GetExtension(filePath).ToLower() == ext
                    ? ImageFormat.Bmp
                    : ImageFormat.Png;

                exportBmp.Save(filePath, format);
            }
        }

        /// <summary>
        /// Scale a bitmap using nearest neighbor interpolation.
        /// </summary>
        public static Bitmap ScaleBitmap(
            Bitmap bmp,
            int xOffset = 0,
            int yOffset = 0,
            int scaleFactor = ImageConstant.DefaultScale)
        {
            int newWidth = bmp.Width * scaleFactor;
            int newHeight = bmp.Height * scaleFactor;

            Bitmap scaledBmp = new Bitmap(newWidth, newHeight);

            using (Graphics gfx = Graphics.FromImage(scaledBmp))
            {
                // Use nearest neighbor interpolation to keep pixels sharp
                gfx.InterpolationMode = InterpolationMode.NearestNeighbor;
                gfx.PixelOffsetMode = PixelOffsetMode.Half;
                gfx.DrawImage(bmp, new Rectangle(xOffset, yOffset, newWidth, newHeight));
            }

            return scaledBmp;
        }
    }
}
