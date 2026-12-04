namespace _1;

class Program
{
    static void Main(string[] args)
    {
        var input = File.ReadAllLines("input.txt").Select(int.Parse).GroupBy(x => x);
        Console.WriteLine("P1: " + input.OrderByDescending(x => x.Count()).Select(x => x.Key).Take(3).Aggregate(1, (x, y) => x * y));
        Console.WriteLine("P2: " + input.OrderByDescending(x => x.Count()).Select(x => x.Key).TakeLast(3).Aggregate(1, (x, y) => x * y));
    }
}
