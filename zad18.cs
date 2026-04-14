int MAX = 1000000;
bool[] czyPierwsza = new bool[MAX + 1];

for (int i = 0; i <= MAX; i++)
{
    czyPierwsza[i] = true;
}

czyPierwsza[0] = false;
czyPierwsza[1] = false;

for (int i = 2; i <= (int)Math.Sqrt(1000000); i++)
{
    if (czyPierwsza[i] == true)
    {
        for (int j = i + i; j <= MAX; j = j + i)
        {
            czyPierwsza[j] = false;
        }
    }
}

for (int i = 2; i <= MAX; i++)
{
    if (czyPierwsza[i] == true)
    {
        Console.Write(i + " ");
    }
}

Console.WriteLine();