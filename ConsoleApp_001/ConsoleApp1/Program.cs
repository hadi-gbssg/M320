using System;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Wie viele Zahlen? ");
            int n = int.Parse(Console.ReadLine() ?? "0");

            int[] zahlen = new int[n];
            MyMath.leseArrayein(zahlen);

            Console.WriteLine($"Mittelwert: {MyMath.mittelwert(zahlen):F2}");
            int min = zahlen[0];
            int max = zahlen[0];
            for (int i = 1; i < zahlen.Length; i++)
            {
                min = MyMath.kleinsterwert(min, zahlen[i]);
                max = MyMath.groessterwert(max, zahlen[i]);
            }

            Console.WriteLine($"Kleinster: {min}");
            Console.WriteLine($"Grösster:  {max}");

            int a = MyMath.ReadInt("a: ");
            int b = MyMath.ReadInt("b: ");
            MyMath.showResult(a, b);

            zahlen = MyMath.reverseArray(zahlen);
            Console.WriteLine("Umgekehrtes Array: " + string.Join(", ", zahlen));

            zahlen = MyMath.SortArray(zahlen);
            Console.WriteLine("Sortiertes Array: " + string.Join(", ", zahlen));
        }
    }
}
