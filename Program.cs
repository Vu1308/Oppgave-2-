using UniSystem.Core;
using UniSystem.Core.Models;

namespace UniSystem.App;

public class Program
{
    private static readonly UniversitetSystem system = new();

    public static void Main()
    {
        system.Seed();
        StartApplikasjon();
    }

    private static void StartApplikasjon()
    {
        while (true)
        {
            try
            {
                Console.WriteLine("\n=== UniSystem ===");
                Console.WriteLine("1. Eksisterende bruker");
                Console.WriteLine("2. Ny bruker");
                Console.WriteLine("0. Avslutt");

                string valg = Les("Valg: ");

                switch (valg)
                {
                    case "1":
                        LoggInnFlyt();
                        break;
                    case "2":
                        RegistrerFlyt();
                        break;
                    case "0":
                        Console.WriteLine("Programmet avsluttes.");
                        return;
                    default:
                        Console.WriteLine("Ugyldig valg. Prøv igjen.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Feil: {ex.Message}");
            }
        }
    }

    private static void LoggInnFlyt()
    {
        string brukernavn = Les("Brukernavn: ");
        string passord = Les("Passord: ");

        Bruker bruker = system.LoggInn(brukernavn, passord);
        Console.WriteLine($"\nInnlogget som {bruker.Navn} ({bruker.Rolle})");

        switch (bruker.Rolle)
        {
            case Rolle.Student:
                StudentMeny(bruker);
                break;
            case Rolle.Faglaerer:
                FaglaererMeny(bruker);
                break;
            case Rolle.Bibliotek:
                BibliotekMeny(bruker);
                break;
        }
    }

    private static void RegistrerFlyt()
    {
        Console.WriteLine("\nVelg rolle:");
        Console.WriteLine("1. Student");
        Console.WriteLine("2. Faglærer");
        Console.WriteLine("3. Bibliotekansatt");

        Rolle rolle = Les("Valg: ") switch
        {
            "1" => Rolle.Student,
            "2" => Rolle.Faglaerer,
            "3" => Rolle.Bibliotek,
            _ => throw new InvalidOperationException("Ugyldig rollevalg.")
        };

        string id = Les("ID: ");
        string navn = Les("Navn: ");
        string epost = Les("E-post: ");
        string brukernavn = Les("Brukernavn: ");
        string passord = Les("Passord: ");

        var bruker = system.RegistrerBruker(id, navn, epost, brukernavn, passord, rolle);
        Console.WriteLine($"Bruker registrert: {bruker}");
    }

    private static void StudentMeny(Bruker student)
    {
        while (true)
        {
            Console.WriteLine("\n--- Studentmeny ---");
            Console.WriteLine("1. Meld på kurs");
            Console.WriteLine("2. Meld av kurs");
            Console.WriteLine("3. Se mine kurs");
            Console.WriteLine("4. Se mine karakterer");
            Console.WriteLine("5. Søk på bøker");
            Console.WriteLine("6. Lån bok");
            Console.WriteLine("7. Lever bok");
            Console.WriteLine("0. Logg ut");

            try
            {
                switch (Les("Valg: "))
                {
                    case "1":
                        system.MeldStudentPaKurs(student, Les("Kurskode: "));
                        Console.WriteLine("Påmelding registrert.");
                        break;
                    case "2":
                        system.MeldStudentAvKurs(student, Les("Kurskode: "));
                        Console.WriteLine("Avmelding registrert.");
                        break;
                    case "3":
                        SkrivListe(system.HentKursForStudent(student));
                        break;
                    case "4":
                        foreach (var karakter in system.HentKaraktererForStudent(student.Id))
                            Console.WriteLine($"{karakter.Key}: {karakter.Value}");
                        break;
                    case "5":
                        SkrivListe(system.SokBok(Les("Søk: ")));
                        break;
                    case "6":
                        system.LaanBok(student, Les("Bok-ID: "));
                        Console.WriteLine("Bok lånt.");
                        break;
                    case "7":
                        system.ReturnerBok(student, Les("Bok-ID: "));
                        Console.WriteLine("Bok levert.");
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Ugyldig valg.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Feil: {ex.Message}");
            }
        }
    }

    private static void FaglaererMeny(Bruker laerer)
    {
        while (true)
        {
            Console.WriteLine("\n--- Faglærermeny ---");
            Console.WriteLine("1. Opprett kurs");
            Console.WriteLine("2. Søk på kurs");
            Console.WriteLine("3. Søk på bøker");
            Console.WriteLine("4. Lån bok");
            Console.WriteLine("5. Lever bok");
            Console.WriteLine("6. Sett karakter");
            Console.WriteLine("7. Registrer pensum");
            Console.WriteLine("0. Logg ut");

            try
            {
                switch (Les("Valg: "))
                {
                    case "1":
                        system.OpprettKurs(
                            laerer,
                            Les("Kurskode: "),
                            Les("Kursnavn: "),
                            double.Parse(Les("Studiepoeng: ")),
                            int.Parse(Les("Maks plasser: ")));
                        Console.WriteLine("Kurs opprettet.");
                        break;
                    case "2":
                        SkrivListe(system.SokKurs(Les("Søk: ")));
                        break;
                    case "3":
                        SkrivListe(system.SokBok(Les("Søk: ")));
                        break;
                    case "4":
                        system.LaanBok(laerer, Les("Bok-ID: "));
                        Console.WriteLine("Bok lånt.");
                        break;
                    case "5":
                        system.ReturnerBok(laerer, Les("Bok-ID: "));
                        Console.WriteLine("Bok levert.");
                        break;
                    case "6":
                        system.SettKarakter(laerer, Les("Kurskode: "), Les("Student-ID: "), Les("Karakter: "));
                        Console.WriteLine("Karakter satt.");
                        break;
                    case "7":
                        system.RegistrerPensum(laerer, Les("Kurskode: "), Les("Pensumtekst: "));
                        Console.WriteLine("Pensum registrert.");
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Ugyldig valg.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Feil: {ex.Message}");
            }
        }
    }

    private static void BibliotekMeny(Bruker bibliotekAnsatt)
    {
        while (true)
        {
            Console.WriteLine("\n--- Bibliotekmeny ---");
            Console.WriteLine("1. Registrer bok");
            Console.WriteLine("2. Se aktive lån");
            Console.WriteLine("3. Se lånehistorikk");
            Console.WriteLine("4. Lever inn bok på vegne av bruker");
            Console.WriteLine("0. Logg ut");

            try
            {
                switch (Les("Valg: "))
                {
                    case "1":
                        system.RegistrerBok(
                            bibliotekAnsatt,
                            Les("Bok-ID: "),
                            Les("Tittel: "),
                            Les("Forfatter: "),
                            int.Parse(Les("År: ")),
                            int.Parse(Les("Antall: ")));
                        Console.WriteLine("Bok registrert.");
                        break;
                    case "2":
                        SkrivListe(system.HentAktiveLaan());
                        break;
                    case "3":
                        SkrivListe(system.HentLaanHistorikk());
                        break;
                    case "4":
                        system.ReturnerBokSomBibliotek(bibliotekAnsatt, Les("Bruker-ID: "), Les("Bok-ID: "));
                        Console.WriteLine("Bok levert inn.");
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Ugyldig valg.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Feil: {ex.Message}");
            }
        }
    }

    private static string Les(string melding)
    {
        Console.Write(melding);
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    private static void SkrivListe<T>(IEnumerable<T> elementer)
    {
        var liste = elementer.ToList();
        if (liste.Count == 0)
        {
            Console.WriteLine("Ingen treff.");
            return;
        }

        foreach (var element in liste)
            Console.WriteLine(element);
    }
}
