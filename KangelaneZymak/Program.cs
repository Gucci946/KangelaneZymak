using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

// ============================================================
// KLASS 1: Kangelane (põhiklass)
// ============================================================
class Kangelane
{
    // Privaatsed isendiväljad — väljastpoolt nähtamatud
    private string nimi;      // kangelase nimi
    private string asukoht;   // linn, kus kangelane tegutseb

    // Konstruktor — määrab nime ja asukoha väärtused
    public Kangelane(string nimi, string asukoht)
    {
        this.nimi = nimi;
        this.asukoht = asukoht;
    }

    // Omadus Nimi — võimaldab lugeda ja muuta nime
    public string Nimi
    {
        get { return nimi; }
        set { nimi = value; }
    }

    // Omadus Asukoht — võimaldab lugeda ja muuta asukohta
    public string Asukoht
    {
        get { return asukoht; }
        set { asukoht = value; }
    }

    // Meetod: päästab 95% ohus olevatest inimestest (ümardatult)
    public virtual int Paasta(int ohus)
    {
        return (int)Math.Round(ohus * 0.95, MidpointRounding.AwayFromZero);
    }

    // Meetod: tagastab kirjelduse kangelase vormi kohta
    public virtual string Vormiriietus()
    {
        return $"{nimi} kannab lihtsat kangelase kostüümi — tumedat mantlit ja maski.";
    }

    // Meetod: tagastab kangelase isikupärase tervituse
    public virtual string Tervitus()
    {
        return $"Tere! Mina olen {nimi} ja kaitse {asukoht} elanikke!";
    }

    // Meetod: annab teada, kas kangelane on missioonil või vaba
    public virtual string MissiooniStaatus()
    {
        return $"{nimi} on praegu vaba ja valmis missiooniks!";
    }

    // ToString: tagastab kangelase lühikirjelduse tekstina
    public override string ToString()
    {
        return $"[Kangelane] {nimi} | Asukoht: {asukoht}";
    }
}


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


// ============================================================
// KLASS 3: Program — põhiloogika ja käivitamine
// ============================================================
class Program
{
    // Staatiline nimekiri kõigi loodud kangelaste hoidmiseks
    static List<Kangelane> kangelased = new List<Kangelane>();

    // Otsib faili mitmest asukohast — töötab igasuguse käivitusviisiga
    static string LeiaFail(string failinimi)
    {
        // 1. Käivitatava faili (.exe) kaust
        string exeDir = AppDomain.CurrentDomain.BaseDirectory;
        string tee1 = Path.Combine(exeDir, failinimi);
        if (File.Exists(tee1)) return tee1;

        // 2. Praegune töökaust
        string tee2 = Path.Combine(Directory.GetCurrentDirectory(), failinimi);
        if (File.Exists(tee2)) return tee2;

        // 3. Projekti juurkaust (3 taset ülespoole bin\Debug\net...\)
        string tee3 = Path.GetFullPath(Path.Combine(exeDir, "..", "..", "..", failinimi));
        if (File.Exists(tee3)) return tee3;

        // Faili ei leitud — tagastame null
        return null;
    }

    // Staatiline meetod: loeb kangelased failist ja lisab nimekirja
    static void LoeKangelasedFailist(string failinimi)
    {
        string tegelikTee = LeiaFail(failinimi);

        // Kui faili ei leita, kuvame veateate ja lõpetame meetodi
        if (tegelikTee == null)
        {
            Console.WriteLine($"VIGA: faili '{failinimi}' ei leitud!");
            Console.WriteLine("Lahendus: pane andmed.txt samasse kausta, kus on Program.cs");
            Console.WriteLine($"Praegune kaust: {Directory.GetCurrentDirectory()}");
            return;
        }

        Console.WriteLine($"Fail leitud: {tegelikTee}");

        // Loeme kõik read failist UTF-8 kodeeringus
        string[] read = File.ReadAllLines(tegelikTee, Encoding.UTF8);

        foreach (string rida in read)
        {
            // Jätame tühjad read vahele
            if (string.IsNullOrWhiteSpace(rida)) continue;

            // Jagame rea '/' märgi järgi kaheks osaks
            string[] osad = rida.Split('/');
            if (osad.Length < 2) continue;

            string nimiOsa = osad[0].Trim();  // nt "Superman*" või "Batman"
            string asukohtOsa = osad[1].Trim();  // nt "London"

            // Kui nimes on '*', loome SuperKangelase, muidu Kangelase
            bool onSuper = nimiOsa.Contains("*");
            string puhasNimi = nimiOsa.Replace("*", "").Trim(); // eemaldame '*' nimest

            if (onSuper)
                kangelased.Add(new SuperKangelane(puhasNimi, asukohtOsa));
            else
                kangelased.Add(new Kangelane(puhasNimi, asukohtOsa));
        }

        Console.WriteLine($"OK: Loeti {kangelased.Count} kangelast.\n");
    }

    // Abimeetod: kuvab ühe kangelase kogu info konsoolis
    static void KuvaKangelaneInfo(Kangelane k, int ohusOlev)
    {
        Console.WriteLine(new string('-', 55));
        Console.WriteLine($"  {k.ToString()}");
        Console.WriteLine(new string('-', 55));
        Console.WriteLine($"  Tervitus     : {k.Tervitus()}");
        Console.WriteLine($"  Vormiriietus : {k.Vormiriietus()}");
        Console.WriteLine($"  Missioon     : {k.MissiooniStaatus()}");
        Console.WriteLine($"  Paastetud    : {k.Paasta(ohusOlev)} / {ohusOlev} inimesest");
        Console.WriteLine(new string('-', 55));
        Console.WriteLine();
    }

    // Programmi käivituspunkt
    static void Main(string[] args)
    {
        // Seadistame konsoolile UTF-8 kodeeringu, et täpitähed kuvataks õigesti
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Console.WriteLine("=== KANGELASTE AGENTUURI INFOSUSTEEM ===");
        Console.WriteLine();

        // 1. Loeme kangelased failist nimekirja
        LoeKangelasedFailist("andmed.txt");

        // Kui nimekiri on tühi, lõpetame programmi
        if (kangelased.Count == 0)
        {
            Console.WriteLine("Nimekirjas pole kangelasi. Kontrolli andmed.txt faili.");
            Console.ReadLine();
            return;
        }

        // 2. Valime nimekirjast vähemalt ühe tava- ja ühe superkangelase
        Kangelane tavakangelane = null;
        SuperKangelane superKangelane = null;

        foreach (Kangelane k in kangelased)
        {
            // Kontrollime, kas tegemist on SuperKangelanega (is-operaator)
            if (k is SuperKangelane sk && superKangelane == null)
                superKangelane = sk;
            else if (!(k is SuperKangelane) && tavakangelane == null)
                tavakangelane = k;
        }

        // 3. Kuvame kõik kangelased nimekirjast koos kogu infoga
        Console.WriteLine("KOIK KANGELASED NIMEKIRJAS:");
        Console.WriteLine();
        foreach (Kangelane k in kangelased)
            KuvaKangelaneInfo(k, 1000);

        // 4. Võrdleme tavakangelast ja superkangelast omavahel
        Console.WriteLine("VORDLUS: Tavakangelane vs SuperKangelane");
        Console.WriteLine(new string('-', 55));

        if (tavakangelane != null && superKangelane != null)
        {
            int ohus = 1000;
            int paastasTava = tavakangelane.Paasta(ohus);
            int paastasSuper = superKangelane.Paasta(ohus);

            Console.WriteLine($"  {tavakangelane.Nimi,-15} paastab: {paastasTava} ({paastasTava / (double)ohus * 100:F1}%)");
            Console.WriteLine($"  {superKangelane.Nimi,-15} paastab: {paastasSuper} ({paastasSuper / (double)ohus * 100:F1}%)");
            Console.WriteLine($"  SuperKangelane paastab rohkem: {paastasSuper - paastasTava} inimest!");
        }

        // 5. Arvutame kõigi kangelaste poolt päästetud inimeste koguarvu
        Console.WriteLine();
        Console.WriteLine("KOKKUVOTE: Koik kangelased koos (1000 ohus):");
        Console.WriteLine(new string('-', 55));
        int kokku = 0;
        foreach (Kangelane k in kangelased)
        {
            int p = k.Paasta(1000);
            kokku += p;
            Console.WriteLine($"  {k.Nimi,-15} -> {p} paastetut");
        }
        Console.WriteLine(new string('-', 55));
        Console.WriteLine($"  KOKKU: {kokku} paastetut koigilt kangelastelt");
        Console.WriteLine();

        // 6. Vastused teoreetilistele küsimustele
        Console.WriteLine("TEOREETILISED KUSIMUSED:");
        Console.WriteLine();
        // virtual ja override võimaldavad alamklassidel meetodeid ümber defineerida
        Console.WriteLine("  1. virtual/override - võimaldab aliklassidel oma");
        Console.WriteLine("     käitumist määrata, säilitades ühise liidese.");
        Console.WriteLine();
        // Liides IPaastja looks ühise lepingu eri kangelase tüüpide vahel
        Console.WriteLine("  2. Liides IPaastja võiks nõuda meetodit Paasta(),");
        Console.WriteLine("     mida saaks kasutada ka robotid, loomad jne.");
        Console.WriteLine();
        // Koguarvu saab lihtsalt tsükliga kokku liita
        Console.WriteLine("  3. Kogupäästetuid saab arvutada foreach-tsükliga.");
        Console.WriteLine();
        // Programmi saab laiendada uute kangelase tüüpidega
        Console.WriteLine("  4. Lisaklassid: RobotKangelane, NoorKangelane jne.");
        Console.WriteLine();

        // Ootame kasutaja sisestust enne programmi sulgemist
        Console.WriteLine("Vajuta Enter et lopetada...");
        Console.ReadLine();
    }
}