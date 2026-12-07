namespace _2;

class Program
{
    static void Main(string[] args)
    {
        List<char> input = File.ReadAllText("input.txt").ToList();
        Console.WriteLine("P1: " + P1(input));
        Console.WriteLine("P2: " + P2(input));
    }

    static int P1(List<char> input)
    {
        // could save the values as we come across? r -> v always 5
        char curr = 'r';
        int dist = 0;
        for (int i = 0; i < input.Count; i++)
        {
            dist += diff(curr, input[i]);
            curr = input[i];
        }

        return dist;
    }

    static int P2(List<char> input)
    {
        // index by r, then just the other letters backwards LMAO
        // you could also distinct this and then expand on letter frequency to calculate faster, 
        return P1(input.OrderBy("rvbgyo".IndexOf).ToList());
    }

    static int mod(int x, int m)
    {
        return (x % m + m) % m;
    }

    static int diff(char from, char to)
    {
        string order = "roygbv";
        int diff = order.IndexOf(to) - order.IndexOf(from);
        int modl = mod(diff, 6);
        modl = modl == 0 ? 6 : modl;

        return modl;
    }
}
