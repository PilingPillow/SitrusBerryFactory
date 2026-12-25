namespace SitrusBerryFactory._utilities
{
    public static class Read
    {
        public static string Value(int value) => string.Empty;
        public static string Pointer(int value) => string.Empty;
        public static string Bool(bool value) => string.Empty;
        public static string ToDo() => string.Empty;
    }

    public static class Length
    {
        public static string Byte(string attr = null) => string.Empty;
        public static string SByte(string attr = null) => string.Empty;
        public static string UInt16(string attr = null) => string.Empty;
        public static string Int16(string attr = null) => string.Empty;
        public static string UInt32(string attr = null) => string.Empty;
        public static string Int32(string attr = null) => string.Empty;
        public static string Variable(string attr = null) => string.Empty;
        public static string Range(int value) => string.Empty;
    }

    public static class Attr
    {
        public static string String(string maxLength, string allowedLength = null) => string.Empty;
        public static string Pointer() => string.Empty;
        public static string Bit(params string[] names) => string.Empty;
    }
}
