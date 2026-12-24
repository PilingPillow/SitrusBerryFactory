using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;
using SitrusBerryFactory._helpers;
using SitrusBerryFactory._utilities;

namespace SitrusBerryFactory._managers._entry
{
    public sealed class FieldData
    {
        public string Key { get; }
        public FieldKind Field { get; }
        public AttrKind Attr { get; }
        public string[] Args { get; }

        public FieldData(
            string key,
            FieldKind field,
            AttrKind attr,
            string[] args)
        {
            Key = key;
            Field = field;
            Attr = attr;
            Args = args;
        }
    }

    public static class DefinitionReader
    {
        /// <summary>
        /// Parses a file and returns a list of FieldData ( an Entry ).
        /// </summary>
        public static List<FieldData> ReadFile(string fileName)
        {
            var fieldDataList = new List<FieldData>();

            // Searhing
            var foundFiles = Directory.GetFiles(
                Path.Combine(Application.StartupPath, "definitions"),
                Path.ChangeExtension(fileName, ExtConstant.Cs),
                SearchOption.AllDirectories);

            // Read the first matching file
            var allLines = File.ReadAllLines(foundFiles[0], Encoding.UTF8);

            foreach (var line in allLines)
            {
                if (!line.TryGetNameAndRightSide(out string key, out string rightSide))
                {
                    continue;
                }

                // Right side
                if (!rightSide.TryDivideMethod(out string fieldStr, out string rawArgStr))
                {
                    continue;
                }

                // Field Kind
                string[] parts = fieldStr.Split('.');
                var fieldKind = (FieldKind)Enum.Parse(typeof(FieldKind), parts[parts.Length - 1]);

                // Read the attributes
                var attrKind = AttrKind.None;
                string[] attrArgs = null;
                if (rawArgStr != string.Empty 
                    && rawArgStr.TryDivideMethod(out string attrStr, out string argsStr)) // There is an attr
                {
                    // Attr Kind
                    parts = attrStr.Split('.');
                    attrKind = (AttrKind)Enum.Parse(typeof(AttrKind), parts[parts.Length - 1]);

                    // Attr Args
                    var trimStr = argsStr.RemoveNameOf();
                    attrArgs = trimStr.Split(new[] { ", " }, StringSplitOptions.None);
                }

                fieldDataList.Add(new FieldData(key, fieldKind, attrKind, attrArgs));
            }

            return fieldDataList;
        }
    }
}
