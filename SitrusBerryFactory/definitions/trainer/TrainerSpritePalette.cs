using SitrusBerryFactory._utilities;

namespace SitrusBerryFactory.definitions.trainer
{
    public static class TrainerSpritePalette
    {
        public static string SpritePaletteOffset = Length.UInt32(Attr.Pointer());
        public static string SpritePaletteIndex = Length.Byte();
        public static string SpritePaletteUnk1 = Length.Byte();
        public static string SpritePaletteUnk2 = Length.Byte();
        public static string SpritePaletteUnk3 = Length.Byte();
    }
}
