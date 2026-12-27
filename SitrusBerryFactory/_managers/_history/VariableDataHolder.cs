using System;
using System.Linq;
using SitrusBerryFactory._helpers;
using SitrusBerryFactory._utilities;

namespace SitrusBerryFactory._managers._history
{
    public sealed class VariableDataHolder
    {
        public Enum Name { get; }
        public int Offset { get; set; }
        public byte[] BinaryData { get; set; }

        public VariableDataHolder(
            Enum enumKey,
            int offset,
            byte[] binaryData)
        {
            Name = enumKey;
            Set(offset, binaryData);
        }

        public void Set(int offset, byte[] binaryData)
        {
            Offset = offset;
            BinaryData = binaryData;
        }

        public void Write(int offset, byte[] binaryData)
        {
            IoHelper.WriteByteArray(
                SharedData.RomData,
                offset,
                binaryData);
        }

        public void Update(
            int newOffset,
            byte[] newBinaryData,
            string desc)
        {
            int oldOffset = Offset;
            byte[] oldBinaryData = (byte[])BinaryData.Clone();

            // Ignores if the same
            if (oldOffset == newOffset
                && oldBinaryData.SequenceEqual(newBinaryData))
            {
                return;
            }

            // Back up
            byte[] oldTargetData = new byte[newBinaryData.Length];
            Buffer.BlockCopy(
                SharedData.RomData,
                newOffset,
                oldTargetData,
                0,
                newBinaryData.Length);

            Write(newOffset, newBinaryData);
            Set(newOffset, newBinaryData);

            var command = new VariableDataCommand(
                this,
                oldOffset,
                oldBinaryData,
                newOffset,
                newBinaryData,
                oldTargetData,
                desc);

            if (command != null)
            {
                SharedData.History.PushCommand(command);
            }
        }
    }
}
