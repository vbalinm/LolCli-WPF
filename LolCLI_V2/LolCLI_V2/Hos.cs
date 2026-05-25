using System;
using System.Globalization;

public class Hos
{
    public string Name { get; }
    public string Title { get; }
    public string Category { get; }
    public string Blurb { get; }
    public double Hp { get; }
    public double HpPerLevel { get; }

    public Hos(string sor)
    {
        string[] reszek = sor.Split(';');
        Name = reszek[0];
        Title = reszek[1];
        Category = reszek[2];
        Blurb = reszek[3];
        Hp = double.Parse(reszek[4].Replace(',', '.'), CultureInfo.InvariantCulture);
        HpPerLevel = double.Parse(reszek[5].Replace(',', '.'), CultureInfo.InvariantCulture);
    }

    public double HpErtek(int szint)
    {
        if (szint < 1 || szint > 18)
            return -1;
        return Hp + (szint - 1) * HpPerLevel;
    }
}