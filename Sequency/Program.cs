using Sequency.Models;

class Program
{
    static void Main(string[] args)
    {
        string path = @"G:\TI - Desenvolvimento e BI\Desenvolvimento";

        string[] files = Files(path, new FilesModel
        {
            Extension = ".css",
            Exact = true,
        });

        foreach (var file in files)
        {
            Console.WriteLine(file);
        }

    }
    public static String[] Directories(String basePath)
    {
        if (!Directory.Exists(basePath))
        {
            Console.WriteLine("Path not found");
            return Array.Empty<string>();
        }

        string[] directories = Directory.GetDirectories(basePath);

        return directories;
    }

    public static String[] Files(String path, FilesModel? options = null)
    {

        if(!Directory.Exists(path))
        {
            Console.WriteLine("Path not found");
            return Array.Empty<string>();
        }

        options ??= new FilesModel();

        string pattern = String.IsNullOrEmpty(options.Extension) ? options.Extension : "*.*";

        SearchOption option = SearchOption.AllDirectories;
        string[] files = Directory.GetFiles(path, pattern, option);

        if(options.Exact)
        {
            files = [.. files.Where(file => file.EndsWith(options.Extension, StringComparison.OrdinalIgnoreCase))];

        }

        return files;
    }
}