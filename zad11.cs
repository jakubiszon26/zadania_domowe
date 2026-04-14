int[] liczby = new int[3];

Console.Write("Podaj pierwsza liczbe: ");
liczby[0] = int.Parse(Console.ReadLine());
Console.Write("Podaj druga liczbe: ");
liczby[1] = int.Parse(Console.ReadLine());
Console.Write("Podaj trzecia liczbe: ");
liczby[2] = int.Parse(Console.ReadLine());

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

Console.WriteLine("Najwieksza z trzech: " + max);
Console.WriteLine("Najmniejsza z trzech: " + min);