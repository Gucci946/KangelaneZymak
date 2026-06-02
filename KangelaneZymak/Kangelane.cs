using System;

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