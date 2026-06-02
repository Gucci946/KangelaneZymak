using System;

// ============================================================
// KLASS 2: SuperKangelane — pärib klassist Kangelane
// ============================================================
class SuperKangelane : Kangelane
{
    // Lisaomadus: osavus vahemikus [1.0, 5.0), määratakse juhuslikult
    private double osavus;

    // Üks juhuslikuarvu generaator kogu klassi jaoks (static)
    private static Random rnd = new Random();

    // Konstruktor — kutsub välja põhiklassi konstruktori ja määrab osavuse
    public SuperKangelane(string nimi, string asukoht) : base(nimi, asukoht)
    {
        // NextDouble() annab [0.0, 1.0), *4 → [0.0, 4.0), +1 → [1.0, 5.0)
        osavus = Math.Round(1.0 + rnd.NextDouble() * 4.0, 2);
    }

    // Omadus Osavus — ainult lugemiseks (get)
    public double Osavus
    {
        get { return osavus; }
    }

    // Override: päästab (95 + osavus)% inimestest — rohkem kui tavakangelane
    public override int Paasta(int ohus)
    {
        double protsent = (95.0 + osavus) / 100.0;
        return (int)Math.Round(ohus * protsent, MidpointRounding.AwayFromZero);
    }

    // Override: superkangelase eriline kostüümi kirjeldus
    public override string Vormiriietus()
    {
        return $"{Nimi} kannab erikostüümi — sätendavat superkangelase ülikonda superosavusega {osavus}!";
    }

    // Override: efektne tervitus suurtähtedega
    public override string Tervitus()
    {
        return $"[SUPER] {Nimi.ToUpper()} on siin — {Asukoht} on kaitstud!";
    }

    // Override: superkangelane on sageli juba missioonil (60% tõenäosus)
    public override string MissiooniStaatus()
    {
        if (rnd.NextDouble() < 0.6)
            return $"{Nimi} on juba missioonil! Oodake kuni ta naaseb...";
        else
            return $"{Nimi} on vaba ja valmis uueks missiooniks!";
    }

    // Override: lisab osavuse info kirjeldusele
    public override string ToString()
    {
        return $"[SuperKangelane] {Nimi} | Asukoht: {Asukoht} | Osavus: {osavus}";
    }
}
