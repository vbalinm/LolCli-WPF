using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        // Beolvasás
        string[] sorok = File.ReadAllLines("champions2017_V2.txt", System.Text.Encoding.UTF8);
        List<Hos> hosok = new List<Hos>();

        foreach (string sor in sorok.Skip(1))
        {
            if (!string.IsNullOrWhiteSpace(sor))
                hosok.Add(new Hos(sor));
        }

        // 2. feladat
        Console.WriteLine("2. feladat: Az allomanyban " + hosok.Count + " hos talalhato");

        // 3. feladat
        Console.WriteLine("\n3. feladat:");
        Hos talalt = null;
        while (talalt == null)
        {
            Console.Write("Kerem adja meg a hos nevet: ");
            string nev = Console.ReadLine();
            talalt = hosok.FirstOrDefault(h => h.Name == nev);
            if (talalt == null)
                Console.WriteLine("Nem talalhato ilyen hos, probalja ujra!");
        }
        Console.WriteLine(talalt.Name + " adatai: HP:" + talalt.Hp.ToString(CultureInfo.InvariantCulture) + "; Kategoria: " + talalt.Category);

        // 5. feladat
        Console.WriteLine("\n5. feladat:");
        Hos legjobb = hosok.OrderByDescending(h => h.HpErtek(15)).First();
        Console.WriteLine("15. szinten a legnagyobb HP-vel rendelkezo hos " + legjobb.Name + "; HP=" + legjobb.HpErtek(15).ToString(CultureInfo.InvariantCulture));

        // 6. feladat
        Console.WriteLine("\n6. feladat:");
        Hos parzival = new Hos("Parzival;a maganvos Hos;Fighter;A cel a kulcs! A cel a tojas!;500;100");

        Console.WriteLine("10. szint: " + (parzival.HpErtek(10) == 1400 ? "OK" : "HIBA") + " (vart: 1400, kapott: " + parzival.HpErtek(10) + ")");
        Console.WriteLine("1. szint:  " + (parzival.HpErtek(1) == 500 ? "OK" : "HIBA") + " (vart: 500, kapott: " + parzival.HpErtek(1) + ")");
        Console.WriteLine("5. szint:  " + (parzival.HpErtek(5) == 900 ? "OK" : "HIBA") + " (vart: 900, kapott: " + parzival.HpErtek(5) + ")");
        Console.WriteLine("18. szint: " + (parzival.HpErtek(18) == 2200 ? "OK" : "HIBA") + " (vart: 2200, kapott: " + parzival.HpErtek(18) + ")");

        Console.ReadKey();
    }
}