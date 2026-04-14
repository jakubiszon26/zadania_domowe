Random r = new Random();
int[] lotek = new int[6];

for (int i = 0; i < lotek.Length; i++)
{
    int wylosowana;
    bool juzByla;

    do
    {
        wylosowana = r.Next(1, 50);
        juzByla = false;

        for (int j = 0; j < i; j++)
        {
            if (lotek[j] == wylosowana)
            {
                juzByla = true;
                break;
            }
        }
    } while (juzByla);

    lotek[i] = wylosowana;
}

Console.WriteLine("Wylosowane liczby:");
for (int i = 0; i < lotek.Length; i++)
{
    Console.Write(lotek[i] + " ");
}
Console.WriteLine();
Console.ReadKey();