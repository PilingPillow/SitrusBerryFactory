using SitrusBerryFactory._utilities;

namespace SitrusBerryFactory._managers._record
{
    public enum RecordKind
    {
        Byte,
        SByte,
        UInt16,
        Int16,
        UInt32,
        Int32,
        Variable,
    }

    public static class RecordExtensions
    {
        /// <summary>
        /// Gets the length of the record type.
        /// </summary>
        public static int GetRecordSize(this RecordKind kind)
        {
            switch (kind)
            {
                case RecordKind.Byte:
                case RecordKind.SByte:
                    return sizeof(byte);

                case RecordKind.UInt16:
                case RecordKind.Int16:
                    return sizeof(ushort);

                case RecordKind.UInt32:
                case RecordKind.Int32:
                    return sizeof(uint);

                default:
                    return InvalidConstant.Val;
            }
        }

        /// <summary>
        /// Checks whether the record type is signed.
        /// </summary>
        public static bool IsSigned(this RecordKind kind) =>
            kind is RecordKind.SByte ||
            kind is RecordKind.Int16 ||
            kind is RecordKind.Int32;
    }

    public enum AttrKind
    {
        String,
        Pointer,
        Bit,
        Unknown,
    }

    public enum StringAttrArgs
    {
        EntryLengthArg,
        AllowedLengthArg,
    }
}
