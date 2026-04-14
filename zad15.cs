Console.Write("Podaj zdanie: ");
string zdanie = Console.ReadLine();

string[] slowa = zdanie.Split(' ');

string wynik = "";
for (int i = slowa.Length - 1; i >= 0; i--)
{
    wynik = wynik + slowa[i];
    if (i != 0)
    {
        wynik = wynik + " ";
    }
}

Console.WriteLine(wynik);