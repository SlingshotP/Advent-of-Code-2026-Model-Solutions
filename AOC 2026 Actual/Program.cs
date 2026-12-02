namespace Day_1_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] input = File.ReadAllLines("input.txt");
            Dictionary<int, int> dic = [];
            foreach (string num in input)
            {
                if (!dic.ContainsKey(int.Parse(num)))
                {
                    dic.Add(int.Parse(num), 1);
                }
                else
                {
                    dic[int.Parse(num)]++;
                }
            }
            int first = dic.MaxBy(entry => entry.Value).Key;
            dic.Remove(first);
            int second = dic.MaxBy(entry => entry.Value).Key;
            dic.Remove(second);
            int third = dic.MaxBy(entry => entry.Value).Key;
            dic.Remove(third);
            Console.WriteLine(first * second * third);
        }
    }
}
