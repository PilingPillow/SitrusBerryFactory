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

            // name
            name = line.Substring(0, eqIndex).Trim().GetLastPart(' ');
            // right side
            rightSide = line.Substring(eqIndex + 1).Trim();

            return true;
        }

        public static bool TryDivideMethod(
            this string line,
            out string method,
            out string rawArgs) // contain ', '
        {
            method = string.Empty;
            rawArgs = string.Empty;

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
            method = line.Substring(0, openParenIndex).GetLastPart('.');

            // Get the args
            int argsLength = closeParenIndex - openParenIndex - 1;
            if (argsLength > 0)
            {
                rawArgs = line.Substring(openParenIndex + 1, argsLength);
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
            return inner.GetLastPart('.');
        }

        private static string GetLastPart(this string str, char sep)
        {
            if (string.IsNullOrEmpty(str))
            {
                return string.Empty;
            }

            int index = str.LastIndexOf(sep);
            return index >= 0 
                ? str.Substring(index + 1) 
                : str;
        }
    }
}
