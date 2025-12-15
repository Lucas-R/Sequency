using Sequency.Models;

namespace Sequency.Utilities
{
    public static class Dir
    {
        public static string[] All(string[] paths, DirModel? options = null)
        {
            if (paths == null || paths.Length == 0)
                return [];

            options ??= new DirModel();

            var ignored = new HashSet<string>(
                options.Ignore,
                StringComparer.OrdinalIgnoreCase
            );

            var result = new List<string>();

            foreach (var path in paths)
            {
                if (!Directory.Exists(path))
                    continue;

                Writer.Clean($"Scanning: {path}");

                var dirs = Directory
                    .EnumerateDirectories(path, "*", SearchOption.AllDirectories)
                    .Where(dir =>
                    {
                        var current = dir;
                        while (!string.IsNullOrEmpty(current))
                        {
                            var name = Path.GetFileName(current);
                            if (ignored.Contains(name))
                                return false;

                            current = Path.GetDirectoryName(current);
                        }

                        return true;
                    });

                result.AddRange(dirs);
            }

            return [..result];
        }
    }
}