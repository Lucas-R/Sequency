namespace Sequency.Utilities
{
    public class Progress(string label, int total)
    {
        private readonly string label = label;
        private readonly int total = total;
        private int current = 0;

        public void Update()
        {
            current += 1;
            int percentage = total == 0
                ? 100
                : (int)((double)current / total * 100);

            Writer.Clean($"{label} {percentage}%");
        }
    }
}
