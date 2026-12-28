using System;
using System.Collections.Generic;
using System.Linq;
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
                fieldData.Attr == AttrKind.Pointer,
                new Dictionary<string, BitThreshold>());

            // Check StringAttr
            if (fieldData.Attr == AttrKind.String)
            {
                string maxLenthKey = fieldData.Args[(int)StringAttrArgs.MaxLengthArg];
                int maxLength = SharedData.Config.GetInt(maxLenthKey);
                int allowedLength = maxLength; // temporarily

                // Second argument ( AllowedLengthArg ) may be omitted
                if (fieldData.Args.Length == Enum.GetNames(typeof(StringAttrArgs)).Length)
                {
                    string AllowedLengthKey = fieldData.Args[(int)StringAttrArgs.AllowedLengthArg];
                    allowedLength = SharedData.Config.GetInt(AllowedLengthKey); // overwrite
                }

                Lengths = new FieldLength(maxLength, allowedLength);
            }
            else
            {
                Lengths = new FieldLength(fieldData.Field.GetFieldSize());
            }

            // Check BitAttr
            if (fieldData.Attr == AttrKind.Bit)
            {
                int currentPos = 0;
                foreach (var bitLengthKey in fieldData.Args)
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

        /// <summary>
        /// For not variable data.
        /// </summary>
        public void UpdateData<T>(
            T newValue,
            string desc)
        {
            var command = CreateUpdateCommand(newValue, desc);

            if (command != null)
            {
                SharedData.History.PushCommand(command);
            }
        }

        public ICommand CreateUpdateCommand<T>(
            T newValue,
            string desc)
        {
            // Store the old data
            byte[] oldBinary = BinaryData;

            SetData(newValue);
            byte[] newBinary = BinaryData;

            // Ignores if the same
            if (oldBinary.SequenceEqual(newBinary))
            {
                return null;
            }

            return new FieldValueCommand(
                this,
                oldBinary,
                newBinary,
                desc);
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
