namespace Day_3_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] input = File.ReadAllLines("input.txt");
            int squares = 0;
            for (int i = 0; i < input.Length; i++)
            {
                string row = input[i];
                for (int j = 0; j < row.Length; j++)
                {
                    if (row[j] == '#')
                    {
                        for (int k = j+1; k < row.Length; k++)
                        {
                            if (row[k] == '#')
                            {
                                int distance = k - j;
                                int newRow = i + distance;
                                if (newRow >= input.Length) continue;
                                if (input[newRow][j] == '#' && input[newRow][k] == '#') squares++;
                            }
                        }
                    }
                }
            }
            Console.WriteLine(squares); // EZ FIRST TRY
        }
    }
}
