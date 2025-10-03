using System;

class Program
{
    static void Main()
    {
        int[] numbers = new int[5];

        // Lexojmë 5 numra
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write("Skriv in tal {0}: ", i + 1);
            numbers[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("\nTalen i omvänd ordning:");

        // Shfaqim në rend të kundërt
        for (int i = numbers.Length - 1; i >= 0; i--)
        {
            Console.WriteLine(numbers[i]);
        }
    }
}

