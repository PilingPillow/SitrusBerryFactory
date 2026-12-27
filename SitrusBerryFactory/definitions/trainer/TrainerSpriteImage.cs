using SitrusBerryFactory._utilities;

namespace SitrusBerryFactory.definitions.trainer
{
    public static class TrainerSpriteImage
    {
        public static string SpriteImageOffset = Length.UInt32(Attr.Pointer());
        public static string SpriteImageDecompSize = Length.UInt16();
        public static string SpriteImageIndex = Length.Byte();
        public static string SpriteImageUnk1 = Length.Byte();
    }
}
