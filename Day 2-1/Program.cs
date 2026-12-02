namespace Day_2_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = File.ReadAllText("input.txt");
            string numberifiedInput = "";
            foreach (char c in input)
            {
                switch (c)
                {
                    case 'r':
                        numberifiedInput += 6;
                        break;
                    case 'o':
                        numberifiedInput += 1;
                        break;
                    case 'y':
                        numberifiedInput += 2;
                        break;
                    case 'g':
                        numberifiedInput += 3;
                        break;
                    case 'b':
                        numberifiedInput += 4;
                        break;
                    case 'v':
                        numberifiedInput += 5;
                        break;
                }
            }
            int distance = numberifiedInput[0] - '0';
            for (int i = 1; i < numberifiedInput.Length; i++)
            {
                int step = (numberifiedInput[i] - numberifiedInput[i - 1]);
                if (step <= 0) step += 6;
                distance += step;
            }
            Console.WriteLine(distance);
        }
    }
}
