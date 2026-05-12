using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

// ============================================================
// KLASS 1: Kangelane (базовый класс)
// ============================================================
class Kangelane
{
    private string nimi;
    private string asukoht;

    public Kangelane(string nimi, string asukoht)
    {
        this.nimi = nimi;
        this.asukoht = asukoht;
    }

    public string Nimi
    {
        get { return nimi; }
        set { nimi = value; }
    }

    public string Asukoht
    {
        get { return asukoht; }
        set { asukoht = value; }
    }

    public virtual int Paasta(int ohus)
    {
        return (int)Math.Round(ohus * 0.95, MidpointRounding.AwayFromZero);
    }

    public virtual string Vormiriietus()
    {
        return $"{nimi} kannab lihtsat kangelase kostüümi — tumedat mantlit ja maski.";
    }

    public virtual string Tervitus()
    {
        return $"Tere! Mina olen {nimi} ja kaitse {asukoht} elanikke!";
    }

    public virtual string MissiooniStaatus()
    {
        return $"{nimi} on praegu vaba ja valmis missiooniks!";
    }

    public override string ToString()
    {
        return $"[Kangelane] {nimi} | Asukoht: {asukoht}";
    }
}


// ============================================================
// KLASS 2: SuperKangelane (наследует Kangelane)
// ============================================================
class SuperKangelane : Kangelane
{
    private double osavus;
    private static Random rnd = new Random();

    public SuperKangelane(string nimi, string asukoht) : base(nimi, asukoht)
    {
        osavus = Math.Round(1.0 + rnd.NextDouble() * 4.0, 2);
    }

    public double Osavus
    {
        get { return osavus; }
    }

    public override int Paasta(int ohus)
    {
        double protsent = (95.0 + osavus) / 100.0;
        return (int)Math.Round(ohus * protsent, MidpointRounding.AwayFromZero);
    }

    public override string Vormiriietus()
    {
        return $"{Nimi} kannab erikostüümi — sätendavat superkangelase ülikonda superosavusega {osavus}!";
    }

    public override string Tervitus()
    {
        return $"[SUPER] {Nimi.ToUpper()} on siin — {Asukoht} on kaitstud!";
    }

    public override string MissiooniStaatus()
    {
        if (rnd.NextDouble() < 0.6)
            return $"{Nimi} on juba missioonil! Oodake kuni ta naaseb...";
        else
            return $"{Nimi} on vaba ja valmis uueks missiooniks!";
    }

    public override string ToString()
    {
        return $"[SuperKangelane] {Nimi} | Asukoht: {Asukoht} | Osavus: {osavus}";
    }
}


// ============================================================
// KLASS 3: Program
// ============================================================
class Program
{
    static List<Kangelane> kangelased = new List<Kangelane>();

    // Ищем andmed.txt в нескольких местах — для любого способа запуска
    static string LeiaFail(string failinimi)
    {
        // 1. Папка с .exe (bin\Debug\net...)
        string exeDir = AppDomain.CurrentDomain.BaseDirectory;
        string tee1 = Path.Combine(exeDir, failinimi);
        if (File.Exists(tee1)) return tee1;

        // 2. Текущая рабочая папка
        string tee2 = Path.Combine(Directory.GetCurrentDirectory(), failinimi);
        if (File.Exists(tee2)) return tee2;

        // 3. Корень проекта (3 уровня вверх от bin\Debug\net8.0\)
        string tee3 = Path.GetFullPath(Path.Combine(exeDir, "..", "..", "..", failinimi));
        if (File.Exists(tee3)) return tee3;

        return null;
    }

    static void LoeKangelasedFailist(string failinimi)
    {
        string tegelikTee = LeiaFail(failinimi);

        if (tegelikTee == null)
        {
            Console.WriteLine($"VIGA: faili '{failinimi}' ei leitud!");
            Console.WriteLine("Lahendus: pane andmed.txt samasse kausta, kus on Program.cs");
            Console.WriteLine($"Praegune kaust: {Directory.GetCurrentDirectory()}");
            return;
        }

        Console.WriteLine($"Fail leitud: {tegelikTee}");

        string[] read = File.ReadAllLines(tegelikTee, Encoding.UTF8);

        foreach (string rida in read)
        {
            if (string.IsNullOrWhiteSpace(rida)) continue;

            string[] osad = rida.Split('/');
            if (osad.Length < 2) continue;

            string nimiOsa = osad[0].Trim();
            string asukohtOsa = osad[1].Trim();

            bool onSuper = nimiOsa.Contains("*");
            string puhasNimi = nimiOsa.Replace("*", "").Trim();

            if (onSuper)
                kangelased.Add(new SuperKangelane(puhasNimi, asukohtOsa));
            else
                kangelased.Add(new Kangelane(puhasNimi, asukohtOsa));
        }

        Console.WriteLine($"OK: Loeti {kangelased.Count} kangelast.\n");
    }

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

    static void Main(string[] args)
    {
        // ИСПРАВЛЕНИЕ: UTF-8 чтобы эстонские буквы отображались правильно
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Console.WriteLine("=== KANGELASTE AGENTUURI INFOSUSTEEM ===");
        Console.WriteLine();

        // 1. Читаем файл
        LoeKangelasedFailist("andmed.txt");

        if (kangelased.Count == 0)
        {
            Console.WriteLine("Nimekirjas pole kangelasi. Kontrolli andmed.txt faili.");
            Console.ReadLine();
            return;
        }

        // 2. Ищем одного обычного и одного супергероя
        Kangelane tavakangelane = null;
        SuperKangelane superKangelane = null;

        foreach (Kangelane k in kangelased)
        {
            if (k is SuperKangelane sk && superKangelane == null)
                superKangelane = sk;
            else if (!(k is SuperKangelane) && tavakangelane == null)
                tavakangelane = k;
        }

        // 3. Выводим всех
        Console.WriteLine("KOIK KANGELASED NIMEKIRJAS:");
        Console.WriteLine();
        foreach (Kangelane k in kangelased)
            KuvaKangelaneInfo(k, 1000);

        // 4. Сравнение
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

        // 5. Итого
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

        Console.WriteLine("TEOREETILISED KUSIMUSED:");
        Console.WriteLine();
        Console.WriteLine("  1. virtual/override - võimaldab aliklassidel oma");
        Console.WriteLine("     käitumist määrata, säilitades ühise liidese.");
        Console.WriteLine();
        Console.WriteLine("  2. Liides IPaastja võiks nõuda meetodit Paasta(),");
        Console.WriteLine("     mida saaks kasutada ka robotid, loomad jne.");
        Console.WriteLine();
        Console.WriteLine("  3. Kogupäästetuid saab arvutada foreach-tsükliga.");
        Console.WriteLine();
        Console.WriteLine("  4. Lisaklassid: RobotKangelane, NoorKangelane jne.");
        Console.WriteLine();

        Console.WriteLine("Vajuta Enter et lopetada...");
        Console.ReadLine();
    }
}