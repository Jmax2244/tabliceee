using System;

class Program
{
    static void Main()
    {
        string[] imiona = { "Czarek", "Bartek", "Rysiu pysiu", "Marek", "Zosia" };

        for (int i = imiona.Length - 1; i >= 0; i--)
        {
            Console.WriteLine(imiona[i]);
        }
    }
}
