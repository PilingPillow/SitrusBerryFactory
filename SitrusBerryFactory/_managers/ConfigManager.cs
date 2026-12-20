using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using SitrusBerryFactory._helpers;
using SitrusBerryFactory._utilities;

namespace SitrusBerryFactory._managers
{
    public sealed class ConfigManager
    {
        private readonly Dictionary<string, int> _intCache = new Dictionary<string, int>();
        private readonly Dictionary<string, bool> _boolCache = new Dictionary<string, bool>();

        private enum InterpType
        {
            Value,
            Pointer,
            Bool,
            ToDo,
        }

        private sealed class ConfigContext
        {
            public string Key { get; }
            public InterpType Kind { get; }
            public string Arg { get; }

            public ConfigContext(
                string key, 
                InterpType kind, 
                string arg)
            {
                Key = key;
                Kind = kind;
                Arg = arg;
            }
        }

        public int GetInt(string key) =>
            _intCache.TryGetValue(key, out var val) 
                ? val 
                : default;
        public bool GetBool(string key) =>
            _boolCache.TryGetValue(key, out var val) 
                ? val
                : default;

        public ConfigManager(string filePath)
        {
            foreach (string line in File.ReadLines(filePath, Encoding.UTF8))
            {
                if (!TrySplitLine(line, out ConfigContext context))
                {
                    continue;
                }

                switch (context.Kind)
                {
                    case InterpType.Value:
                        int value = ParseToNumber(context.Arg);
                        _intCache[context.Key] = value;
                        break;
                    case InterpType.Pointer:
                        int pointer = ParseToNumber(context.Arg);
                        if (SharedData.RomData.TryReadPointer(pointer, out int offset))
                        {
                            _intCache[context.Key] = offset;
                        }
                        break;
                    case InterpType.Bool:
                        bool result = Convert.ToBoolean(context.Arg);
                        _boolCache[context.Key] = result;
                        break;
                    case InterpType.ToDo:
                        break;
                }
            }

            // helper
            int ParseToNumber(string str)
            {
                if (str.StartsWith(PrefixConstant.Hex)) // 0x
                {
                    string hexPart = str.Substring(PrefixConstant.Hex.Length);
                    return ConvHelper.ParseHexToInt(hexPart);
                }

                // Decimal
                return Convert.ToInt32(str.RemoveSpace());
            }
        }

        private static bool TrySplitLine(string line, out ConfigContext context)
        {
            context = null;

            if (string.IsNullOrWhiteSpace(line))
            {
                return false;
            }

            // Whether contain '='
            int eqIndex = line.IndexOf('=');
            if (eqIndex < 0)
            {
                return false;
            }
            var leftSide = line.Substring(0, eqIndex).Trim();
            var rightSide = line.Substring(eqIndex + 1).RemoveSpace();

            // Split at ' '
            string[] leftTokens = leftSide.Split(' ');
            // Get the key name
            var key = leftTokens[leftTokens.Length - 1];

            // Get the kind
            int openParenIndex = rightSide.IndexOf('(');
            int closeParenIndex = rightSide.LastIndexOf(')');
            if (openParenIndex < 0 || closeParenIndex < 0)
            {
                return false;
            }
            var kindStr = rightSide.Substring(0, openParenIndex);
            InterpType kind = (InterpType)Enum.Parse(typeof(InterpType), kindStr);

            // Get the arg
            string arg = kind != InterpType.ToDo
                ? rightSide.Substring(openParenIndex + 1, closeParenIndex - openParenIndex - 1)
                : string.Empty;

            context = new ConfigContext(key, kind, arg);
            return true;
        }
    }
}
