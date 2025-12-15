using System.Text.RegularExpressions;

namespace Sequency.Utilities
{
    public static class Reader
    {
        public static IEnumerable<String> Lines(String path)
        {
            if (!System.IO.File.Exists(path))
            {
                Console.WriteLine("Path not found");
                yield break;
            }

            foreach (var line in System.IO.File.ReadAllLines(path))
            {
                yield return line;
            }
        }

        public static (bool found, string? between) Search(string line, string pattern)
        {
            if (string.IsNullOrEmpty(line) || string.IsNullOrEmpty(pattern))
                return (false, null);

            Regex regex = new (pattern, RegexOptions.IgnoreCase);

            var match = regex.Match(line);

            if(match.Success)
            {
                return (true, match.Groups[1].Value);
            }

            return (false, null);
        }
    }
}
