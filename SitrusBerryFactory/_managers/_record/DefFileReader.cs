using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SitrusBerryFactory._helpers;
using SitrusBerryFactory._utilities;

namespace SitrusBerryFactory._managers._record
{
    /// <summary>
    /// The order of separated values in each line.
    /// </summary>
    public enum RecordDataOrder
    {
        KeyName,
        RecordKind,
        AttrKinds,
    }

    public sealed class RecordData
    {
        public string Key { get; }
        public RecordKind Record { get; }
        public Dictionary<AttrKind, string[]> Attrs { get; }

        public RecordData(
            string key,
            RecordKind record,
            Dictionary<AttrKind, string[]> attrs)
        {
            Key = key;
            Record = record;
            Attrs = attrs;
        }
    }

    public static class DefFileReader
    {
        /// <summary>
        /// Parses a file and returns a list of RecordData.
        /// </summary>
        public static List<RecordData> Create(string fileName)
        {
            var splitLines = ReadFile(fileName);
            return ReadRecords(splitLines);
        }

        private static List<string[]> ReadFile(string fileName)
        {
            List<string[]> splitLines = new List<string[]>();

            var foundFiles = Directory.GetFiles(
                Path.Combine(Application.StartupPath, "Definitions"),
                Path.ChangeExtension(fileName, ExtConstant.Def),
                SearchOption.AllDirectories);

            // Read the first matching file
            var allLines = File.ReadAllLines(foundFiles[0], Encoding.UTF8);

            foreach (var line in allLines)
            {
                // Skip empty lines
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                // Split by colons
                var parts = line
                    .Split(':')
                    .Select(p => p.RemoveSpace())
                    .ToArray();

                splitLines.Add(parts);
            }

            return splitLines;
        }

        private static List<RecordData> ReadRecords(List<string[]> splitLines)
        {
            var recordDataList = new List<RecordData>();

            foreach (var line in splitLines)
            {
                string key = line[(int)RecordDataOrder.KeyName];

                string recordStr = line[(int)RecordDataOrder.RecordKind];
                var recordKind = (RecordKind)Enum.Parse(typeof(RecordKind), recordStr);

                // Read the attribute
                var attrs = new Dictionary<AttrKind, string[]>();
                for (int i = (int)RecordDataOrder.AttrKinds; i < line.Length; i++)
                {
                    string attrStr = line[i];

                    // Find the parentheses ( must have )
                    var openParenIndex = attrStr.IndexOf('(');
                    var closeParenIndex = attrStr.LastIndexOf(')');

                    // Parse the attribute kind
                    var attrKind = (AttrKind)Enum.Parse(typeof(AttrKind), attrStr.Substring(0, openParenIndex));

                    // Extract the attribute arguments
                    var argsStr = attrStr.Substring(openParenIndex + 1, closeParenIndex - openParenIndex - 1);

                    // Split arguments by commas
                    var argParts = argsStr
                        .Split(',')
                        .Select(p => p.RemoveSpace())
                        .ToArray();

                    // Store the attribute and its arguments
                    attrs[attrKind] = argParts;
                }

                recordDataList.Add(new RecordData(key, recordKind, attrs));
            }

            return recordDataList;
        }
    }
}
