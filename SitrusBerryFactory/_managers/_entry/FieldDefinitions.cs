using SitrusBerryFactory._utilities;

namespace SitrusBerryFactory._managers._entry
{
    public enum FieldKind
    {
        Byte,
        SByte,
        UInt16,
        Int16,
        UInt32,
        Int32,
        Variable,
        Range,
    }

    public static class FieldExtensions
    {
        public static int GetFieldSize(this FieldKind kind)
        {
            switch (kind)
            {
                case FieldKind.Byte:
                case FieldKind.SByte:
                    return sizeof(byte);

                case FieldKind.UInt16:
                case FieldKind.Int16:
                    return sizeof(ushort);

                case FieldKind.UInt32:
                case FieldKind.Int32:
                    return sizeof(uint);

                default:
                    return InvalidConstant.Val;
            }
        }

        public static bool IsSigned(this FieldKind kind) =>
            kind is FieldKind.SByte ||
            kind is FieldKind.Int16 ||
            kind is FieldKind.Int32;
    }

    public enum AttrKind
    {
        String,
        Pointer,
        Bit,
        None,
    }

    public enum StringAttrArgs
    {
        MaxLengthArg,
        AllowedLengthArg,
    }
}
