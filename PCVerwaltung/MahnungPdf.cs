using System;
using System.Linq;
using PCVerwaltung.Classes;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace PCVerwaltung
{
    /// <summary>
    /// Erzeugt aus einer Mahnung ein PDF-Dokument.
    /// </summary>
    public class MahnungPdf
    {
        private readonly Mahnung _mahnung;

        public MahnungPdf(Mahnung mahnung)
        {
            _mahnung = mahnung ?? throw new ArgumentException("Mahnung ist Pflicht.");
        }

        /// <summary>
        /// Speichert die Mahnung als PDF unter dem angegebenen Pfad.
        /// </summary>
        public void Speichern(string pfad)
        {
            Document.Create(dokument => dokument.Page(seite =>
            {
                seite.Size(PageSizes.A4);
                seite.Margin(40);
                seite.DefaultTextStyle(stil => stil.FontSize(11));
                seite.Header().Element(KopfBauen);
                seite.Content().Column(InhaltBauen);
                seite.Footer().Element(FussBauen);
            })).GeneratePdf(pfad);
        }

        private void KopfBauen(IContainer container)
        {
            var firma = App.Firma;
            container.PaddingBottom(10).Column(spalte =>
            {
                spalte.Item().Text(firma.Name).Bold().FontSize(14);
                spalte.Item().Text(ZeilenZusammenfuegen(firma.Strasse, $"{firma.Plz} {firma.Ort}", firma.Telefon, firma.Email));
            });
        }

        private void InhaltBauen(ColumnDescriptor spalte)
        {
            spalte.Spacing(8);
            var rechnung = _mahnung.Rechnung;
            spalte.Item().Text(MahnungsStufe(_mahnung.Stufe)).Bold().FontSize(20);
            spalte.Item().PaddingVertical(8).Text(AdresseErmitteln(rechnung.Kunde));
            spalte.Item().Text($"Rechnungsnummer: {rechnung.Rechnungsnummer}");
            spalte.Item().Text($"Rechnungsdatum: {rechnung.Datum:dd.MM.yyyy}");
            spalte.Item().Text($"Fällig seit: {(rechnung.Faellig.HasValue ? rechnung.Faellig.Value.ToString("dd.MM.yyyy") : "-")}");
            spalte.Item().Text($"Mahndatum: {_mahnung.Datum:dd.MM.yyyy}");
            spalte.Item().PaddingTop(8).Text($"Offener Betrag: {_mahnung.OffenerBetrag:0.00} €");
            spalte.Item().Text($"Mahngebühr: {_mahnung.Gebuehr:0.00} €");
            spalte.Item().Text($"Verzugszinsen: {_mahnung.Verzugszinsen:0.00} €");
            spalte.Item().Text($"Gesamtbetrag: {_mahnung.Gesamtbetrag:0.00} €").Bold();
            spalte.Item().PaddingTop(8).Text("Bitte begleichen Sie den Gesamtbetrag umgehend.");
        }

        private static string AdresseErmitteln(Kunde k)
        {
            var zeilen = new[] { $"{k.Vorname} {k.Nachname}".Trim(), k.Strasse, $"{k.Plz} {k.Ort}".Trim() };
            return string.Join("\n", zeilen.Where(zeile => !string.IsNullOrEmpty(zeile)));
        }

        private void FussBauen(IContainer container)
        {
            var firma = App.Firma;
            var steuernummerZeile = string.IsNullOrEmpty(firma.Steuernummer) ? "" : $"Steuernummer: {firma.Steuernummer}";
            var bankZeile = ZeilenZusammenfuegen(
                string.IsNullOrEmpty(firma.Bank) ? "" : $"Bank: {firma.Bank}",
                string.IsNullOrEmpty(firma.Iban) ? "" : $"IBAN: {firma.Iban}").Replace("\n", ", ");

            container.BorderTop(1).BorderColor(Colors.Grey.Lighten1).PaddingTop(4).Column(spalte =>
            {
                var angaben = ZeilenZusammenfuegen(steuernummerZeile, bankZeile);
                if (angaben.Length > 0)
                {
                    spalte.Item().Text(angaben);
                }
            });
        }

        private string MahnungsStufe(int stufe)
        {
            switch (stufe)
            {
                case 1: return "Zahlungserinnerung";
                case 2: return "1. Mahnung";
                case 3: return "2. Mahnung (letzte Mahnung)";
                default: return "Mahnung";
            }
        }

        private string ZeilenZusammenfuegen(params string[] teile)
        {
            return string.Join("\n", teile.Where(t => !string.IsNullOrEmpty(t)));
        }
    }
}
