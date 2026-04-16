using UniSystem.Core;
using UniSystem.Core.Models;
using Xunit;

namespace UniSystem.Tests;

public class UniversitetSystemTests
{
    private UniversitetSystem LagSystemMedData()
    {
        var system = new UniversitetSystem();
        system.Seed();
        return system;
    }

    [Fact]
    public void LoggInn_ReturnererRiktigBruker_NarBrukernavnOgPassordErKorrekt()
    {
        var system = LagSystemMedData();

        var bruker = system.LoggInn("ali", "1234");

        Assert.Equal("S1", bruker.Id);
        Assert.Equal(Rolle.Student, bruker.Rolle);
    }

    [Fact]
    public void OpprettKurs_KasterException_NarKurskodeFinnesFraFor()
    {
        var system = LagSystemMedData();
        var laerer = system.LoggInn("claudio", "1234");

        Assert.Throws<InvalidOperationException>(() =>
            system.OpprettKurs(laerer, "PRO100", "Nytt Programmeringskurs", 10, 25));
    }

    [Fact]
    public void MeldStudentPaKurs_KasterException_NarStudentMeldesPaSammeKursToGanger()
    {
        var system = LagSystemMedData();
        var student = system.LoggInn("ali", "1234");

        system.MeldStudentPaKurs(student, "PRO100");

        Assert.Throws<InvalidOperationException>(() =>
            system.MeldStudentPaKurs(student, "PRO100"));
    }

    [Fact]
    public void LaanOgReturBok_OppdatererBadeBokOgLaanHistorikk()
    {
        var system = LagSystemMedData();
        var student = system.LoggInn("ali", "1234");

        var laan = system.LaanBok(student, "BK1");
        system.ReturnerBok(student, "BK1");

        Assert.False(laan.Aktiv);
        Assert.NotNull(laan.ReturDato);
        Assert.Equal(0, system.Boker["BK1"].Utlant);
        Assert.Equal(system.Boker["BK1"].Antall, system.Boker["BK1"].Tilgjengelig);
    }
}
