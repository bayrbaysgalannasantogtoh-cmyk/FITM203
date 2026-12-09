using System;
using System.Text.RegularExpressions;

namespace MongolHeritage
{
    public static class TextUtil
    {
        private static readonly char[] Separators = { ',', ';', '|' };

        
        public static string Normalize(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            string s = input.Trim().ToLowerInvariant().Replace('ё', 'е');
            s = Regex.Replace(s, @"\s+", " ");
            return s.Trim(' ', '.', ',', '!', '?', '…', '"', '\'', '«', '»');
        }

        
        public static bool Matches(string userInput, string expectedList)
        {
            string n = Normalize(userInput);
            if (n.Length == 0 || string.IsNullOrWhiteSpace(expectedList)) return false;
            foreach (string part in expectedList.Split(Separators, StringSplitOptions.RemoveEmptyEntries))
            {
                if (Normalize(part) == n) return true;
            }
            return false;
        }

        public static string FirstAnswer(string expectedList)
        {
            if (string.IsNullOrWhiteSpace(expectedList)) return string.Empty;
            return expectedList.Split(Separators, StringSplitOptions.RemoveEmptyEntries)[0].Trim();
        }
    }
}
