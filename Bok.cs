namespace UniSystem.Core.Models;

public class Bok
{
    public string Id { get; }
    public string Tittel { get; }
    public string Forfatter { get; }
    public int Ar { get; }
    public int Antall { get; }
    public int Utlant { get; private set; }
    public int Tilgjengelig => Antall - Utlant;

    public Bok(string id, string tittel, string forfatter, int ar, int antall)
    {
        if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(tittel) || string.IsNullOrWhiteSpace(forfatter))
            throw new ArgumentException("Bokdata kan ikke være tomme.");
        if (antall <= 0)
            throw new ArgumentException("Antall må være større enn 0.");

        Id = id.Trim();
        Tittel = tittel.Trim();
        Forfatter = forfatter.Trim();
        Ar = ar;
        Antall = antall;
    }

    public bool LaanUt()
    {
        if (Tilgjengelig <= 0)
            return false;

        Utlant++;
        return true;
    }

    public bool LeverInn()
    {
        if (Utlant <= 0)
            return false;

        Utlant--;
        return true;
    }

    public bool Matcher(string tekst)
    {
        string verdi = (tekst ?? string.Empty).Trim();
        return Id.Contains(verdi, StringComparison.OrdinalIgnoreCase)
               || Tittel.Contains(verdi, StringComparison.OrdinalIgnoreCase)
               || Forfatter.Contains(verdi, StringComparison.OrdinalIgnoreCase);
    }

    public override string ToString() => $"[{Id}] {Tittel} - {Forfatter} ({Ar}) {Tilgjengelig}/{Antall} tilgjengelig";
}
