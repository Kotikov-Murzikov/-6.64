
using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите n: ");
        int n = int.Parse(Console.ReadLine());

        int[] d = { 64, 32, 16, 8, 4, 2, 1 };
        int r = n;
        Console.WriteLine($"Dlia viplati {n} nado:");
        foreach (int de in d)
        {
            int c = r / de;
            if (c > 0)
            {
                Console.WriteLine($"Kupur po {de}: {c}");
                r %= de; ;
            }
        }
        if (r > 0)
        Console.WriteLine($"Ostalos`: {r}");

    }
}