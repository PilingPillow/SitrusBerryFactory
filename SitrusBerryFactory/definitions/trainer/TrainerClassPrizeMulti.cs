using SitrusBerryFactory._utilities;

namespace SitrusBerryFactory.definitions
{
    public static class TrainerClassPrizeMulti
    {
        public static string ClassNameIndex = Length.Byte(Attr.Bit(nameof(Test1), nameof(Test2)));
        public static string ClassPrizeMulti = Length.Byte();
        public static string ClassPrizeMultiUnk1 = Length.Byte();
        public static string ClassPrizeMultiUnk2 = Length.Byte();

        public static string Test1 = Length.Range(4);
        public static string Test2 = Length.Range(12);
    }
}
