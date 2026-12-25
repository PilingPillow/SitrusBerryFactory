namespace SitrusBerryFactory._utilities
{
    public static class BinaryConstant
    {
        // Radix
        public const int HexBase = 16;
        public const int BitsPerByte = 8;
        public const int NibbleShift = 4;

        // Digits
        public const int HexCharsPerByte = BitsPerByte / NibbleShift;
        public const int OffsetDigits = HexCharsPerByte * sizeof(uint);

        // Address range
        public const int BaseAddr = 0x08000000;
        public const int EndAddr = 0x0FFFFFFF;
    }

    public static class MaskConstant
    {
        public const int Nibble = 0x0F;
        public const int Byte = 0xFF;
    }

    public static class CharConstant
    {
        public const byte Padding = 0x0;
        public const byte FreeSpace = 0xFF;
        public const byte Newline = 0xFE;
        public const byte Terminator = 0xFF;
    }

    public static class PrefixConstant
    {
        public const string Hex = "0x";
        public const string Button = "btn";
        public const string MenuItem = "tsmi";
    }

    public static class ExtConstant
    {
        public const string Gba = "gba";
        public const string Bmp = "bmp";
        public const string Cs = "cs";
    }

    public static class InvalidConstant
    {
        public const int Val = -1;
        public const string Str = "Invalid";
    }

    public static class FilterConstant
    {
        public const string RomFile = "ROM Files|*.gba";
        public const string BinImportExport = "BIN Files (*.bin)|*.bin";
        public const string ImageImport = "Image Files (*.png;*.bmp)|*.png;*.bmp";
        public const string ImageExport = "PNG Image (*.png)|*.png|BMP Image (*.bmp)|*.bmp";
    }

    public static class ImageConstant
    {
        // Palette
        public const int PalColorCount = 16;
        public const int BytesPerColor = 2;
        public const int ColorChannelMulti = 8;
        public const int RedShift = 0;
        public const int GreenShift = 5;
        public const int BlueShift = 10;
        public const int RedMask = 0x1F;
        public const int GreenMask = 0x3E0;
        public const int BlueMask = 0x7C00;

        // Image
        public const int Bpp4 = 4;
        public const int PixelsPerByte = BinaryConstant.BitsPerByte / Bpp4;
        public const int TileSize = 8;
        public const int SpriteSize = 64;
        public const int BytesPerTile = TileSize * TileSize / PixelsPerByte;
        public const int DefaultScale = 2;
    }

    public static class KvpConstant
    {
        public const int Key = 0;
        public const int Val = 1;
        public const int PartsCount = 2;
    }
}
