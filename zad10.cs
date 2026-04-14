Random r = new Random();
int[] tablica = new int[15];

for (int i = 0; i < tablica.Length; i++)
{
    int n = r.Next(0, 101);
    tablica[i] = n;
}

Console.WriteLine("Elementy tablicy:");
foreach (int element in tablica)
{
    Console.Write(element + " ");
}
Console.WriteLine();

int indexMax = 0;
for (int i = 0; i < tablica.Length; i++)
{
    if (tablica[i] > tablica[indexMax])
    {
        indexMax = i;
    }
}

int indexMin = 0;
for (int i = 0; i < tablica.Length; i++)
{
    if (tablica[i] < tablica[indexMin])
    {
        indexMin = i;
    }
}

Console.WriteLine("Maksimum: " + tablica[indexMax] + " (indeks " + indexMax + ")");
Console.WriteLine("Minimum: " + tablica[indexMin] + " (indeks " + indexMin + ")");
Console.ReadKey();