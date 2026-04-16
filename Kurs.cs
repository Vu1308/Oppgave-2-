namespace UniSystem.Core.Models;

public class Kurs
{
    private readonly HashSet<string> studentIds = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, string> karakterer = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<string> pensum = new();

    public string Kode { get; }
    public string Navn { get; }
    public double Studiepoeng { get; }
    public int MaksPlasser { get; }
    public string LaererId { get; }

    public IReadOnlyCollection<string> StudentIds => studentIds;
    public IReadOnlyCollection<string> Pensum => pensum.AsReadOnly();

    public Kurs(string kode, string navn, double studiepoeng, int maksPlasser, string laererId)
    {
        if (string.IsNullOrWhiteSpace(kode) || string.IsNullOrWhiteSpace(navn) || string.IsNullOrWhiteSpace(laererId))
            throw new ArgumentException("Kursdata kan ikke være tomme.");
        if (studiepoeng <= 0)
            throw new ArgumentException("Studiepoeng må være større enn 0.");
        if (maksPlasser <= 0)
            throw new ArgumentException("Maks plasser må være større enn 0.");

        Kode = kode.Trim();
        Navn = navn.Trim();
        Studiepoeng = studiepoeng;
        MaksPlasser = maksPlasser;
        LaererId = laererId.Trim();
    }

    public void MeldPa(Bruker student)
    {
        if (student.Rolle != Rolle.Student)
            throw new InvalidOperationException("Bare studenter kan meldes på kurs.");
        if (studentIds.Contains(student.Id))
            throw new InvalidOperationException("Studenten er allerede meldt på dette kurset.");
        if (studentIds.Count >= MaksPlasser)
            throw new InvalidOperationException("Kurset er fullt.");

        studentIds.Add(student.Id);
        if (!student.KursKoder.Contains(Kode, StringComparer.OrdinalIgnoreCase))
            student.KursKoder.Add(Kode);
    }

    public void MeldAv(Bruker student)
    {
        if (!studentIds.Remove(student.Id))
            throw new InvalidOperationException("Studenten er ikke meldt på dette kurset.");

        student.KursKoder.RemoveAll(k => k.Equals(Kode, StringComparison.OrdinalIgnoreCase));
        karakterer.Remove(student.Id);
    }

    public void SettKarakter(string laererId, string studentId, string karakter)
    {
        if (!LaererId.Equals(laererId, StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("Du kan bare sette karakter i kurs du underviser.");
        if (!studentIds.Contains(studentId))
            throw new InvalidOperationException("Studenten er ikke meldt på kurset.");

        string[] gyldigeKarakterer = { "A", "B", "C", "D", "E", "F", "Bestatt", "Ikke bestatt" };
        if (!gyldigeKarakterer.Contains(karakter, StringComparer.OrdinalIgnoreCase))
            throw new ArgumentException("Ugyldig karakter.");

        karakterer[studentId] = karakter.Trim();
    }

    public string? HentKarakter(string studentId)
    {
        return karakterer.TryGetValue(studentId, out var karakter) ? karakter : null;
    }

    public void RegistrerPensum(string laererId, string tekst)
    {
        if (!LaererId.Equals(laererId, StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("Du kan bare registrere pensum i kurs du underviser.");
        if (string.IsNullOrWhiteSpace(tekst))
            throw new ArgumentException("Pensum kan ikke være tomt.");
        if (pensum.Any(p => p.Equals(tekst.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Dette pensumet er allerede registrert.");

        pensum.Add(tekst.Trim());
    }

    public bool Matcher(string tekst)
    {
        string verdi = (tekst ?? string.Empty).Trim();
        return Kode.Contains(verdi, StringComparison.OrdinalIgnoreCase)
               || Navn.Contains(verdi, StringComparison.OrdinalIgnoreCase);
    }

    public override string ToString() => $"[{Kode}] {Navn} - {Studiepoeng} sp ({studentIds.Count}/{MaksPlasser})";
}
