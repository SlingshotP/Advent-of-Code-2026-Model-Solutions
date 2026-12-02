namespace Day_2_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = File.ReadAllText("input.txt");
            string numberifiedInput = "";
            int distance = 0;
            int rCount = 0;
            int oCount = 0;
            int yCount = 0;
            int gCount = 0;
            int bCount = 0;
            int vCount = 0;
            foreach (char c in input)
            {
                switch (c)
                {
                    case 'r':
                        rCount++;
                        break;
                    case 'o':
                        oCount++;
                        break;
                    case 'y':
                        yCount++;
                        break;
                    case 'g':
                        gCount++;
                        break;
                    case 'b':
                        bCount++;
                        break;
                    case 'v':
                        vCount++;
                        break;
                }
            }
            distance += rCount * 6;
            distance += (oCount - 1) * 6;
            distance += (yCount - 1) * 6;
            distance += (gCount - 1) * 6;
            distance += (bCount - 1) * 6;
            distance += (vCount - 1) * 6;
            distance += 5 * 5; // adding 5 once for the
                               // switch to each new
                               // letter (starting on red)

            Console.WriteLine(distance);
        }
    }
}
