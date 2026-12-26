namespace ConsoleApp1;

class Program
{
    static void Main(string[] args)
    {

        int[] arr = [1, 2, 3, 4, 5];
        arr.Select(e => e * 2)
        .OrderDescending();
        foreach (var item in arr)
        {
            Console.WriteLine($"Next entry is {item}");
        }

        var p = Console.ReadLine();

    }
}
