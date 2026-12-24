using System;
using SitrusBerryFactory._utilities;

namespace SitrusBerryFactory._helpers
{
    public static class CSharpCodeSplitter
    {
        public static bool TryGetNameAndRightSide(
            this string line, 
            out string name, 
            out string rightSide)
        {
            name = string.Empty;
            rightSide = string.Empty;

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

            // left side
            var leftSide = line.Substring(0, eqIndex).Trim();
            // Split at ' '
            string[] leftTokens = leftSide.Split(' ');
            // Get the name
            name = leftTokens[leftTokens.Length - 1];

            // right side
            rightSide = line.Substring(eqIndex + 1).Trim();

            return true;
        }

        public static bool TryDivideMethod(
            this string line,
            out string method,
            out string args) // contain ', '
        {
            method = string.Empty;
            args = string.Empty;

            if (string.IsNullOrEmpty(line))
            {
                return false;
            }

            // Get the method
            int openParenIndex = line.IndexOf('(');
            int closeParenIndex = line.LastIndexOf(')');
            if (openParenIndex < 0 || closeParenIndex < 0)
            {
                return false;
            }
            method = line.Substring(0, openParenIndex);

            // Get the args
            int argsLength = closeParenIndex - openParenIndex - 1;
            if (argsLength > 0)
            {
                args = line.Substring(openParenIndex + 1, argsLength);
            }

            return true;
        }

        public static string RemoveNameOf(this string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return string.Empty;
            }

            int openParenIndex = str.IndexOf('(');
            int closeParenIndex = str.LastIndexOf(')');
            if (openParenIndex < 0 || closeParenIndex < 0)
            {
                return string.Empty;
            }

            string inner = str.Substring(openParenIndex + 1, closeParenIndex - openParenIndex - 1);

            int dotIndex = inner.LastIndexOf('.');
            return dotIndex >= 0 
                ? inner.Substring(dotIndex + 1) 
                : inner;
        }
    }
}
