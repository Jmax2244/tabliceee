using System;

class Program
{
    static void Main()
    {
        int[] liczby = { 12, 5, 30, -2, 17 };

        int max = liczby[0];
        int min = liczby[0];

        for (int i = 1; i < liczby.Length; i++)
        {
            if (liczby[i] > max)
            {
                max = liczby[i];
            }

            if (liczby[i] < min)
            {
                min = liczby[i];
            }
        }

        Console.WriteLine("Najwiekszy element: " + max);
        Console.WriteLine("Najmniejszy element: " + min);
    }
}
