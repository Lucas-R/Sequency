using Sequency.Models;

namespace Sequency.Utilities
{
    public static class Archive
    {
        public static string[] All(string path, FilesModel? options = null)
        {
            if (!Directory.Exists(path))
                return Array.Empty<string>();

            options ??= new FilesModel();

            var ignoredDirs = new HashSet<string>(
                options.Ignore,
                StringComparer.OrdinalIgnoreCase
            );

            var files = Directory
                .EnumerateFiles(path, "*.*", SearchOption.AllDirectories)
                .Where(file =>
                {
                    var directory = Path.GetDirectoryName(file);
                    while (!string.IsNullOrEmpty(directory))
                    {
                        var dirName = Path.GetFileName(directory);
                        if (ignoredDirs.Contains(dirName))
                            return false;

                        directory = Path.GetDirectoryName(directory);
                    }

                    return true;
                });

            if (!string.IsNullOrEmpty(options.Extension))
            {
                files = options.Exact
                    ? files.Where(f => f.EndsWith(options.Extension, StringComparison.OrdinalIgnoreCase))
                    : files.Where(f => Path.GetExtension(f)
                        .Equals(options.Extension, StringComparison.OrdinalIgnoreCase));
            }

            return [.. files];
        }
    }
}
