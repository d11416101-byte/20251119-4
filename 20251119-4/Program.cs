namespace _20251119_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int i = 0;
            while (i < 100)
            {
                i += 1;
                if (i % 2 == 0)
                {
                    continue;
                }

                Console.WriteLine(i);
            }

        }
    }
}
