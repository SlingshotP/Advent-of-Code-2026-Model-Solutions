namespace Day_3_2
{
    internal class Program
    {
        static void Main(string[] args) // 2147 too high
        {
            string[] input = File.ReadAllLines("input.txt");
            int squares = 0;
            for (int currentRow = 0; currentRow < input.Length; currentRow++)
            {
                string row = input[currentRow];
                for (int currentCol = 0; currentCol < row.Length; currentCol++)
                {
                    if (row[currentCol] == '#') // this is always the top left corner
                    {
                        for (int otherRows = currentRow + 1; otherRows < input.Length; otherRows++)
                        {
                            string otherRow = input[otherRows];
                            List<int> ignoreTheseCols = [];
                            for (int otherCols = 0; otherCols <= currentCol; otherCols++) // only check trees below + to the left to avoid duplicate counts
                            {
                                if (otherRow[otherCols] == '#')
                                {
                                    if (ignoreTheseCols.Contains(otherCols)) continue;
                                    int colDistance = Math.Abs(otherCols - currentCol);
                                    int rowDistance = otherRows - currentRow;
                                    int newRow = currentRow + colDistance;
                                    int newCol = currentCol + rowDistance;
                                    if (newRow >= input.Length) continue;
                                    if (newCol >= row.Length) continue;
                                    int otherNewRow = otherRows + colDistance;
                                    int otherNewCol = otherCols + rowDistance;
                                    if (otherNewRow >= input.Length) continue;
                                    if (otherNewCol >= row.Length) continue;
                                    if (input[newRow][newCol] == '#' && input[otherNewRow][otherNewCol] == '#') // finding the other two corners + checking them
                                    {
                                        squares++;
                                        ignoreTheseCols.Add(newCol); // dont think i need this anymore but dont wanna delete in case it breaks
                                    }
                                }
                            }
                        }
                    }
                }
            }
            Console.WriteLine(squares);
        }
    }
}
