namespace Sequency.Models
{
    public class FilesModel
    {
        public string Extension { get; set; } = "*.*";
        public Boolean Exact { get; set; } = false;
        public string[] Ignore { get; set; } = [];
    }
}
