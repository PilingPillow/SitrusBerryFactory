using System;
using SitrusBerryFactory._helpers;
using SitrusBerryFactory._utilities;

namespace SitrusBerryFactory._managers._entry
{
    public static class FieldValueConv
    {
        public static T ConvBytesToModel<T>(this FieldValueHolder fieldValue)
        {
            var maxLength = fieldValue.Lengths.MaxLength;
            var binaryData = fieldValue.BinaryData;

            // String
            if (fieldValue.Lengths.AllowedLength > 0)
            {
                return (T)Convert.ChangeType(
                    SharedData.Charmap.BytesToString(binaryData, 0, maxLength),
                    typeof(T));
            }

            int rawFieldValue = binaryData.ReadAsInt(
                0,
                maxLength,
                isLittleEndian: false,
                isSigned: fieldValue.Interps.IsSigned);

            // Pointer
            if (fieldValue.Interps.IsPointer)
            {
                return rawFieldValue == 0
                    ? (T)Convert.ChangeType(InvalidConstant.Val, typeof(T))
                    : (T)Convert.ChangeType(rawFieldValue - BinaryConstant.BaseAddr, typeof(T));
            }

            return (T)Convert.ChangeType(rawFieldValue, typeof(T));
        }

        public static byte[] ConvModelToBytes<T>(
            this T value,
            FieldValueHolder fieldValue)
        {
            int maxLength = fieldValue.Lengths.MaxLength;

            // To merge
            byte[] result = new byte[maxLength];
            Array.Copy(fieldValue.BinaryData, result, maxLength);

            // String
            if (fieldValue.Lengths.AllowedLength > 0)
            {
                // AllowedLength
                byte[] bytes = SharedData.Charmap.StringToBytes(
                    Convert.ToString(value),
                    appendTerminator: true,
                    targetLength: fieldValue.Lengths.AllowedLength);

                // MaxLength
                Array.Copy(bytes, result, Math.Min(bytes.Length, maxLength));

                return result;
            }

            int rawValue = Convert.ToInt32(value);

            // Pointer
            if (fieldValue.Interps.IsPointer)
            {
                rawValue = rawValue == InvalidConstant.Val
                    ? 0
                    : rawValue + BinaryConstant.BaseAddr;
            }

            result.WriteInt(
                0,
                maxLength,
                rawValue,
                isLittleEndian: false);

            return result;
        }
    }
}
