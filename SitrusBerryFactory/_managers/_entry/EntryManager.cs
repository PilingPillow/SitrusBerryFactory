using System.Collections.Generic;
using System.Linq;

namespace SitrusBerryFactory._managers._entry
{
    public sealed class Entry
    {
        public int Index { get; }
        public int Size { get; }

        private readonly Dictionary<string, FieldValueHolder> _fields = new Dictionary<string, FieldValueHolder>();
        public FieldValueHolder this[string key] => _fields[key];

        public Entry(
            int baseOffset,
            int index,
            List<FieldValueHolder> fields)
        {
            Index = index;
            Size = fields.Sum(f => f.Lengths.MaxLength);

            int targetOffset = baseOffset + (Index * Size);

            // Each field
            int currentPos = 0;
            foreach (var field in fields)
            {
                field.Offset = targetOffset + currentPos;
                _fields.Add(field.Key, field);

                currentPos += field.Lengths.MaxLength;
            }
        }
    }

    public sealed class Table
    {
        public List<Entry> Entries { get; }

        public Table(
            string defName,
            int baseOffset,
            int count)
        {
            Entries = new List<Entry>();

            // Analyzes the .def file
            var fieldDataList = DefinitionReader.ReadFile(defName);

            // For each Entry
            for (int i = 0; i < count; i++)
            {
                var entryFields = new List<FieldValueHolder>();

                // For each Field
                for (int j = 0; j < fieldDataList.Count; j++)
                {
                    var fieldValue = new FieldValueHolder(fieldDataList[j]);
                    entryFields.Add(fieldValue);
                }

                Entries.Add(new Entry(baseOffset, i, entryFields));
            }
        }
    }
}
