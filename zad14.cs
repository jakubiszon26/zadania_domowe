Console.Write("Podaj tekst: ");
string tekst = Console.ReadLine();

char[] znaki = tekst.ToCharArray();

char pierwszyZnak = znaki[0];
znaki[0] = znaki[znaki.Length - 1];
znaki[znaki.Length - 1] = pierwszyZnak;

string wynik = new string(znaki);
Console.WriteLine(wynik);