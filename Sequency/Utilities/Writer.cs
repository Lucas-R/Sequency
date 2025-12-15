namespace Sequency.Utilities
{
    public static class Writer
    {
        public static void Clean(string msg)
        {
            int width = Console.WindowWidth;
            Console.Write("\r" + new string(' ', width - 1));
            Console.Write("\r" + msg);
        }
    }
}
