namespace Day_1_2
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
            int first = dic.MinBy(entry => entry.Value).Key;
            dic.Remove(first);
            int second = dic.MinBy(entry => entry.Value).Key;
            dic.Remove(second);
            int third = dic.MinBy(entry => entry.Value).Key;
            dic.Remove(third);
            Console.WriteLine(first * second * third);
        }
    }
}
