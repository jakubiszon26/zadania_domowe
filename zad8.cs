string[] imiona1 = { "Andrzej", "Ania", "Tymoteusz", "Kuba" };
string[] imiona2 = { "Andrzej", "Ania", "Tymoteusz", "Alicja" };

Console.WriteLine("Wspolne imiona:");

for (int i = 0; i < imiona1.Length; i++)
{
    for (int j = 0; j < imiona2.Length; j++)
    {
        if (imiona1[i] == imiona2[j])
        {
            bool juzWypisane = false;
            for (int k = 0; k < i; k++)
            {
                if (imiona1[k] == imiona1[i])
                {
                    juzWypisane = true;
                }
            }

            if (juzWypisane == false)
            {
                Console.WriteLine(imiona1[i]);
            }
        }
    }
}