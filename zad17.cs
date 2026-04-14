int[,] trojkat = new int[4, 4];
int wartosc = 10;

for (int i = 0; i < 4; i++)
{
    for (int j = 0; j <= i; j++)
    {
        trojkat[i, j] = wartosc;
        wartosc--;
    }
}

for (int i = 0; i < 4; i++)
{
    for (int j = 0; j <= i; j++)
    {
        Console.Write($"{trojkat[i, j]}");
    }
    Console.WriteLine();
}
