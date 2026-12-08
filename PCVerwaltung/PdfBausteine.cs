using System.Linq;
using PCVerwaltung.Classes;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace PCVerwaltung;

public static class PdfBausteine
{
    /// <summary>
    /// Führt mehrere Zeilen zu einer einzigen zusammen, indem leere Zeilen entfernt werden.
    /// </summary>
    /// <param name="zeilen">Die zu verarbeitenden Zeilen.</param>
    /// <returns>Eine einzelne Zeichenkette mit den zusammengeführten Zeilen.</returns>
    public static string ZeilenZusammenfuegen(params string[] zeilen)
    {
        return string.Join("\n", zeilen.Where(zeile => !string.IsNullOrEmpty(zeile)));
    }

    /// <summary>
    /// Formatiert einen Container mit einer unteren Randlinie und vertikalem Padding.
    /// </summary>
    /// <param name="behaelter">Der zu formatierende Container.</param>
    /// <returns>Der formatierte Container.</returns>
    public static IContainer ZelleFormatieren(IContainer behaelter)
    {
        return behaelter.BorderBottom(1).BorderColor(Colors.Grey.Lighten1).PaddingVertical(4);
    }

    /// <summary>
    /// Erstellt eine formatierte Adresszeile aus den Daten eines Kunden.
    /// </summary>
    /// <param name="k">Der Kunde, dessen Adresse erstellt werden soll.</param>
    /// <returns>Die formatierte Adresszeile.</returns>
    public static string Adresse(Kunde k)
    {
        var zeilen = new[]
        {
            $"{k.Vorname} {k.Nachname}".Trim(),
            k.Strasse,
            $"{k.Plz} {k.Ort}".Trim()
        };
        return ZeilenZusammenfuegen(zeilen);
    }

    /// <summary>
    /// Fügt den Kopf einer PDF-Datei hinzu, der Firmenname und -adresse enthält.
    /// </summary>
    /// <param name="container">Der Container, in den der Kopf eingefügt wird.</param>
    /// <param name="firma">Die Firma, deren Daten im Kopf angezeigt werden sollen.</param>
    public static void Kopf(IContainer container, Firma firma)
    {
        container.PaddingBottom(10).Column(spalte =>
        {
            spalte.Item().Text(firma.Name).Bold().FontSize(14);
            spalte.Item().Text(ZeilenZusammenfuegen(firma.Strasse, $"{firma.Plz} {firma.Ort}", firma.Telefon, firma.Email));
        });
    }

    /// <summary>
    /// Fügt den Fuß einer PDF-Datei hinzu, der Steuernummer, Bankdaten und Hinweise enthält.
    /// </summary>
    /// <param name="container">Der Container, in den der Fuß eingefügt wird.</param>
    /// <param name="firma">Die Firma, deren Daten im Fuß angezeigt werden sollen.</param>
    /// <param name="hinweis">Ein optionaler Hinweis, der im Fuß angezeigt werden soll.</param>
    public static void Fuss(IContainer container, Firma firma, string hinweis)
    {
        var steuernummerZeile = string.IsNullOrEmpty(firma.Steuernummer) ? "" : $"Steuernummer: {firma.Steuernummer}";
        var bankZeile = ZeilenZusammenfuegen(string.IsNullOrEmpty(firma.Bank) ? "" : $"Bank: {firma.Bank}", string.IsNullOrEmpty(firma.Iban) ? "" : $"IBAN: {firma.Iban}").Replace("\n", ", ");
        container.BorderTop(1).BorderColor(Colors.Grey.Lighten1).PaddingTop(4).Column(spalte =>
        {
            var angaben = ZeilenZusammenfuegen(steuernummerZeile, bankZeile);
            if (angaben.Length > 0) spalte.Item().Text(angaben).FontSize(9).FontColor(Colors.Grey.Darken1);
            if (!string.IsNullOrEmpty(hinweis)) spalte.Item().Text(hinweis).FontSize(9).FontColor(Colors.Grey.Darken1);
        });
    }
}
