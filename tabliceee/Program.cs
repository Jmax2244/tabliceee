int[] liczby = { 5, 10, 15, 20 };
int suma = 0;

for (int i = 0; i < liczby.Length; i++)
{
    suma += liczby[i]; 
}

Console.WriteLine("Suma liczb: " + suma);
