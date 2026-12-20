using System;
using System.Collections.Generic;
using SitrusBerryFactory._helpers;
using SitrusBerryFactory._managers._history;
using SitrusBerryFactory._utilities;

namespace SitrusBerryFactory._managers._entry
{
    public sealed class FieldValueHolder
    {
        public string Key { get; }
        public int Offset { get; set; }
        public FieldLength Lengths { get; }
        public ValueInterpretations Interps { get; }
        public byte[] BinaryData
        {
            get
            {
                var length = Lengths.MaxLength;
                byte[] buffer = new byte[length];
                Buffer.BlockCopy(SharedData.RomData, Offset, buffer, 0, length);
                return buffer;
            }

            set
            {
                Buffer.BlockCopy(value, 0, SharedData.RomData, Offset, Lengths.MaxLength);
            }
        }

        public FieldValueHolder(FieldData fieldData)
        {
            Key = fieldData.Key;

            // Create Interps
            Interps = new ValueInterpretations(
                fieldData.Field.IsSigned(),
                fieldData.Attrs.ContainsKey(AttrKind.Pointer),
                new Dictionary<string, BitThreshold>());

            // Check StringAttr
            if (fieldData.Attrs.TryGetValue(AttrKind.String, out string[] lengths))
            {
                string maxLenthKey = lengths[(int)StringAttrArgs.MaxLengthArg];
                int maxLength = SharedData.Config.GetInt(maxLenthKey);
                int allowedLength = maxLength; // temporarily

                // Second argument ( AllowedLengthArg ) may be omitted
                if (lengths.Length == Enum.GetNames(typeof(StringAttrArgs)).Length)
                {
                    string AllowedLengthKey = lengths[(int)StringAttrArgs.AllowedLengthArg];
                    allowedLength = SharedData.Config.GetInt(AllowedLengthKey); // overwrite
                }

                Lengths = new FieldLength(maxLength, allowedLength);
            }
            else
            {
                Lengths = new FieldLength(fieldData.Field.GetFieldSize());
            }

            // Check BitAttr
            if (fieldData.Attrs.TryGetValue(AttrKind.Bit, out string[] args))
            {
                int currentPos = 0;
                foreach (var bitLengthKey in args)
                {
                    int bitLength = SharedData.Config.GetInt(bitLengthKey);
                    int startBit = Lengths.MaxLength * BinaryConstant.BitsPerByte - currentPos - bitLength;
                    Interps.BitMapping[bitLengthKey] = new BitThreshold(startBit, bitLength);

                    currentPos += bitLength;
                }
            }
        }

        public T GetData<T>(Func<FieldValueHolder, T> converter = null)
        {
            return converter != null
                ? converter(this)
                : FieldValueConv.ConvBytesToModel<T>(this);
        }

        public void SetData<T>(
            T newValue,
            Func<T, FieldValueHolder, byte[]> converter = null)
        {
            BinaryData = converter != null
                    ? converter(newValue, this)
                    : FieldValueConv.ConvModelToBytes(newValue, this);
        }
    }

    public sealed class FieldLength
    {
        public int MaxLength { get; }
        public int AllowedLength { get; }

        public FieldLength(
            int maxLength,
            int allowedLength = InvalidConstant.Val)
        {
            MaxLength = maxLength;
            AllowedLength = allowedLength;
        }
    }

    public sealed class ValueInterpretations
    {
        public bool IsSigned { get; }
        public bool IsPointer { get; }
        public Dictionary<string, BitThreshold> BitMapping { get; }

        public ValueInterpretations(
            bool isSigned,
            bool isPointer,
            Dictionary<string, BitThreshold> bitMapping)
        {
            IsSigned = isSigned;
            IsPointer = isPointer;
            BitMapping = bitMapping;
        }
    }
}
