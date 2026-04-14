Console.WriteLine("Podaj liczby oddzielone spacjami:");
string[] liczby = Console.ReadLine().Split(' ');

bool posiadaNieparzystosc = false;
int i = 0;

while (i < liczby.Length && posiadaNieparzystosc == false)
{
    if (int.Parse(liczby[i]) % 2 != 0)
    {
        posiadaNieparzystosc = true;
    }
    i++;
}

if (posiadaNieparzystosc == true)
{
    Console.WriteLine("Tablica posiada liczbe nieparzysta");
}
else
{
    Console.WriteLine("Tablica nie posiada liczby nieparzystej");
}
