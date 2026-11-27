using System;
using System.Collections.ObjectModel;
using Xunit;

namespace PCVerwaltung.Tests;

public class GefilterteListeTests
{
    private static ObservableCollection<string> Quelle() =>
        new ObservableCollection<string> { "Ryzen 5", "Core i7", "Ryzen 9" };

    [Fact]
    public void Filter_IstNichtVonGrossKleinschreibungAbhaengig()
    {
        var liste = new GefilterteListe<string>(Quelle(), s => s);

        liste.Suchtext = "RYZ";

        Assert.Equal(new[] { "Ryzen 5", "Ryzen 9" }, liste.Anzeige);
    }

    [Fact]
    public void LeererSuchtext_ZeigtAlles()
    {
        var liste = new GefilterteListe<string>(Quelle(), s => s);

        Assert.Equal(3, liste.Anzeige.Count);
    }

    [Fact]
    public void Hinzufuegen_PassenderEintragErscheint_UnpassenderNicht()
    {
        var quelle = Quelle();
        var liste = new GefilterteListe<string>(quelle, s => s);
        liste.Suchtext = "ryzen";

        quelle.Add("Ryzen 7");
        quelle.Add("Xeon");

        Assert.Contains("Ryzen 7", liste.Anzeige);
        Assert.DoesNotContain("Xeon", liste.Anzeige);
    }

    [Fact]
    public void Entfernen_AktualisiertAnzeige()
    {
        var quelle = Quelle();
        var liste = new GefilterteListe<string>(quelle, s => s);

        quelle.Remove("Core i7");

        Assert.DoesNotContain("Core i7", liste.Anzeige);
        Assert.Equal(2, liste.Anzeige.Count);
    }

    [Fact]
    public void Ersetzen_AktualisiertAnzeige()
    {
        var quelle = Quelle();
        var liste = new GefilterteListe<string>(quelle, s => s);

        quelle[0] = "x";

        Assert.Contains("x", liste.Anzeige);
        Assert.DoesNotContain("Ryzen 5", liste.Anzeige);
    }

    [Fact]
    public void Filtern_VeraendertQuelleNicht()
    {
        var quelle = Quelle();
        var liste = new GefilterteListe<string>(quelle, s => s);

        liste.Suchtext = "core";

        Assert.Equal(3, quelle.Count);
        Assert.Single(liste.Anzeige);
    }

    [Fact]
    public void NachTrennen_KeineAktualisierungMehr()
    {
        var quelle = Quelle();
        var liste = new GefilterteListe<string>(quelle, s => s);

        liste.Trennen();
        quelle.Add("Ryzen 7");

        Assert.Equal(3, liste.Anzeige.Count);
    }

    [Fact]
    public void NullQuelle_WirftArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new GefilterteListe<string>(null!, s => s));
    }

    [Fact]
    public void NullSuchtextWaehler_WirftArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new GefilterteListe<string>(Quelle(), null!));
    }
}
