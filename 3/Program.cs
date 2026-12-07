namespace _3;

class Program
{
    static void Main(string[] args)
    {
        List<List<bool>> grid = File.ReadAllLines("input.txt").Select(x => x.Select(y => y == '#').ToList()).ToList();
        int P1squares = 0;
        List<Tuple<int, int, int>> P2squares = [];

        for (int y = 0; y < grid.Count() - 1; y++)
        {
            for (int x = 0; x < grid[y].Count() - 1; x++)
            {
                if (grid[y][x]) // now scan right
                {
                    for (int scan = x + 1; scan < grid[y].Count(); scan++)
                    {
                        // if we find another '#' then jump down the same distance, then jump left the same distance
                        if (grid[y][scan] && y + scan - x < grid[y].Count() && grid[y + scan - x][scan] && grid[y + scan - x][x])
                        {
                            P1squares++;
                        }
                    }
                }
            }
        }
        Console.WriteLine("P1: " + P1squares);
        Console.WriteLine("P2: " + P2squares.Distinct().Count());

    }
}
