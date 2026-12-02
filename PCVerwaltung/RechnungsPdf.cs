using System;
using System.Linq;
using PCVerwaltung.Classes;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace PCVerwaltung
{
    /// <summary>
    /// Erzeugt aus einer Rechnung ein PDF-Dokument.
    /// </summary>
    public class RechnungsPdf
    {
        private readonly Rechnung _rechnung;

        public RechnungsPdf(Rechnung rechnung)
        {
            _rechnung = rechnung ?? throw new ArgumentException("Rechnung ist Pflicht.");
        }

        /// <summary>
        /// Speichert die Rechnung als PDF unter dem angegebenen Pfad.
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
                    spalte.Item().Text(angaben).FontSize(9).FontColor(Colors.Grey.Darken1);
                }
                if (_rechnung.Finanzierung != Finanzierung.Barkauf && !_rechnung.IstStorno)
                {
                    spalte.Item().Text($"Zahlbar innerhalb von {firma.ZahlungszielTage} Tagen.").FontSize(9).FontColor(Colors.Grey.Darken1);
                }
            });
        }

        private void InhaltBauen(ColumnDescriptor spalte)
        {
            spalte.Spacing(8);
            spalte.Item().Text(_rechnung.IstStorno ? "Stornorechnung" : "Rechnung").Bold().FontSize(20);
            spalte.Item().Text($"Rechnungsnummer: {_rechnung.Rechnungsnummer}");
            spalte.Item().Text($"Datum: {_rechnung.Datum:dd.MM.yyyy}");
            if (_rechnung.IstStorno)
            {
                spalte.Item().Text(StornoBezugErmitteln());
            }
            spalte.Item().PaddingVertical(8).Text(AdresseErmitteln());
            if (_rechnung.PC != null && _rechnung.Anzahl > 1)
            {
                spalte.Item().Text($"{_rechnung.Anzahl} × Konfiguration {_rechnung.PC.Name}, Einzelpreis {_rechnung.PC.Gesamtpreis:0.00} €, Gesamt {_rechnung.Zwischensumme:0.00} €");
            }
            spalte.Item().Element(PositionenTabelle);
            if (_rechnung.RabattProzent > 0)
            {
                spalte.Item().Text($"Zwischensumme: {_rechnung.Zwischensumme:0.00} €");
                spalte.Item().Text(_rechnung.RabattText);
            }
            spalte.Item().Text($"Netto: {_rechnung.Nettosumme:0.00} €");
            spalte.Item().Text($"MwSt 19 %: {_rechnung.Mehrwertsteuer:0.00} €");
            spalte.Item().Text($"Brutto: {_rechnung.Bruttosumme:0.00} €").Bold();
            spalte.Item().Text($"Zahlungsart: {_rechnung.Finanzierung}");
            if (_rechnung.IstFinanzierung)
            {
                spalte.Item().Text($"Zinssatz: {_rechnung.Jahreszins:0.##} % p. a.");
                spalte.Item().Text($"Laufzeit: {_rechnung.LaufzeitMonate} Monate");
                spalte.Item().Text($"Monatliche Rate: {_rechnung.MonatlicheRate:0.00} €");
                spalte.Item().Text($"Zinsanteil: {_rechnung.Zinsanteil:0.00} €");
                spalte.Item().Text($"Endpreis: {_rechnung.Endpreis:0.00} €").Bold();
            }
            else if (_rechnung.RabattProzent > 0)
            {
                spalte.Item().Text($"Barkauf mit Rabatt {_rechnung.RabattProzent:0.##} %, Preis für den Kunden: {_rechnung.Bruttosumme:0.00} €");
            }
            if (_rechnung.Faellig.HasValue)
            {
                spalte.Item().Text($"Zahlbar bis {_rechnung.Faellig:dd.MM.yyyy}");
            }
        }

        private string StornoBezugErmitteln()
        {
            var original = App.Rechnungen.FirstOrDefault(r => r.Rechnungsnummer == _rechnung.StornoVon);
            return original == null
                ? $"zu Rechnung {_rechnung.StornoVon}"
                : $"zu Rechnung {original.Rechnungsnummer} vom {original.Datum:dd.MM.yyyy}";
        }

        private string AdresseErmitteln()
        {
            var k = _rechnung.Kunde;
            var zeilen = new[] { $"{k.Vorname} {k.Nachname}".Trim(), k.Strasse, $"{k.Plz} {k.Ort}".Trim() };
            return string.Join("\n", zeilen.Where(zeile => !string.IsNullOrEmpty(zeile)));
        }

        private void PositionenTabelle(IContainer behaelter)
        {
            if (_rechnung.IstTeileRechnung)
            {
                TeilePositionenTabelle(behaelter);
                return;
            }

            behaelter.Table(tabelle =>
            {
                tabelle.ColumnsDefinition(spalten =>
                {
                    spalten.RelativeColumn(4);
                    spalten.RelativeColumn(1);
                });
                tabelle.Header(kopf =>
                {
                    kopf.Cell().Element(ZelleFormatieren).Text("Bezeichnung").Bold();
                    kopf.Cell().Element(ZelleFormatieren).AlignRight().Text("Preis").Bold();
                });
                foreach (var position in _rechnung.Positionen)
                {
                    tabelle.Cell().Element(ZelleFormatieren).Text(position.Bezeichnung);
                    tabelle.Cell().Element(ZelleFormatieren).AlignRight().Text($"{position.Preis:0.00} €");
                }
            });
        }

        private static IContainer ZelleFormatieren(IContainer behaelter)
        {
            return behaelter.BorderBottom(1).BorderColor(Colors.Grey.Lighten1).PaddingVertical(4);
        }

        // Tabelle einer Teile-Rechnung: Pos., Bezeichnung, Menge, Einzelpreis, Summe
        private void TeilePositionenTabelle(IContainer behaelter)
        {
            // Bei Stornorechnungen sind Einzelpreis und Summe negativ
            decimal vorzeichen = _rechnung.IstStorno ? -1m : 1m;

            behaelter.Table(tabelle =>
            {
                tabelle.ColumnsDefinition(spalten =>
                {
                    spalten.RelativeColumn(1);
                    spalten.RelativeColumn(5);
                    spalten.RelativeColumn(1);
                    spalten.RelativeColumn(2);
                    spalten.RelativeColumn(2);
                });
                tabelle.Header(kopf =>
                {
                    kopf.Cell().Element(ZelleFormatieren).Text("Pos.").Bold();
                    kopf.Cell().Element(ZelleFormatieren).Text("Bezeichnung").Bold();
                    kopf.Cell().Element(ZelleFormatieren).AlignRight().Text("Menge").Bold();
                    kopf.Cell().Element(ZelleFormatieren).AlignRight().Text("Einzelpreis").Bold();
                    kopf.Cell().Element(ZelleFormatieren).AlignRight().Text("Summe").Bold();
                });

                int laufendeNummer = 1;
                foreach (var position in _rechnung.Artikelpositionen)
                {
                    tabelle.Cell().Element(ZelleFormatieren).Text(laufendeNummer.ToString());
                    tabelle.Cell().Element(ZelleFormatieren).Text($"{position.Komponente.Hersteller} {position.Komponente.Modell}");
                    tabelle.Cell().Element(ZelleFormatieren).AlignRight().Text(position.Menge.ToString());
                    tabelle.Cell().Element(ZelleFormatieren).AlignRight().Text($"{position.Einzelpreis * vorzeichen:0.00} €");
                    tabelle.Cell().Element(ZelleFormatieren).AlignRight().Text($"{position.Summe * vorzeichen:0.00} €");
                    laufendeNummer++;
                }
            });
        }

        private static string ZeilenZusammenfuegen(params string[] zeilen)
        {
            return string.Join("\n", zeilen.Where(zeile => !string.IsNullOrEmpty(zeile)));
        }
    }
}
