namespace UniSystem.Core.Models;

public class Laan
{
    public string Id { get; }
    public string BrukerId { get; }
    public string BokId { get; }
    public DateTime LaanDato { get; }
    public DateTime? ReturDato { get; private set; }
    public bool Aktiv => ReturDato == null;

    public Laan(string id, string brukerId, string bokId)
    {
        if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(brukerId) || string.IsNullOrWhiteSpace(bokId))
            throw new ArgumentException("Lånedata kan ikke være tomme.");

        Id = id.Trim();
        BrukerId = brukerId.Trim();
        BokId = bokId.Trim();
        LaanDato = DateTime.Today;
    }

    public void Returner()
    {
        if (!Aktiv)
            throw new InvalidOperationException("Lånet er allerede avsluttet.");

        ReturDato = DateTime.Today;
    }

    public override string ToString()
    {
        return Aktiv
            ? $"{Id} - Bok:{BokId}, Bruker:{BrukerId}, Aktivt lån"
            : $"{Id} - Bok:{BokId}, Bruker:{BrukerId}, Levert {ReturDato:dd.MM.yyyy}";
    }
}
