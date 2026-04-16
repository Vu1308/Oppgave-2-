namespace UniSystem.Core.Models;

public class Bruker
{
    public string Id { get; }
    public string Navn { get; }
    public string Epost { get; }
    public string Brukernavn { get; }
    public string Passord { get; private set; }
    public Rolle Rolle { get; }
    public List<string> KursKoder { get; } = new();

    public Bruker(string id, string navn, string epost, string brukernavn, string passord, Rolle rolle)
    {
        if (string.IsNullOrWhiteSpace(id) ||
            string.IsNullOrWhiteSpace(navn) ||
            string.IsNullOrWhiteSpace(epost) ||
            string.IsNullOrWhiteSpace(brukernavn) ||
            string.IsNullOrWhiteSpace(passord))
        {
            throw new ArgumentException("Brukerdata kan ikke være tomme.");
        }

        Id = id.Trim();
        Navn = navn.Trim();
        Epost = epost.Trim();
        Brukernavn = brukernavn.Trim();
        Passord = passord.Trim();
        Rolle = rolle;
    }

    public bool SjekkPassord(string passord)
    {
        return Passord.Equals((passord ?? string.Empty).Trim(), StringComparison.Ordinal);
    }

    public override string ToString() => $"{Id} - {Navn} ({Rolle})";
}
