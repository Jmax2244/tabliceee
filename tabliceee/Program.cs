using System;

class Program
{
    static void Main()
    {
        int[] liczby = { 2, 7, 10, 13, 4, 9 };

        int ileParzystych = 0;

        foreach (int liczba in liczby)
        {
            if (liczba % 2 == 0)
            {
                ileParzystych++;
            }
        }

        Console.WriteLine("Liczb parzystych: " + ileParzystych);
    }
}
