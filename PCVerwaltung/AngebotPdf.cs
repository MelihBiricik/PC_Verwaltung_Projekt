using System;
using System.Collections.Generic;
using System.Linq;
using PCVerwaltung.Classes;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace PCVerwaltung
{
    /// <summary>
    /// Generiert ein PDF für ein Angebot.
    /// </summary>
    public class AngebotPdf
    {
        private readonly Angebot _angebot;

        /// <summary>
        /// Initialisiert eine neue Instanz.
        /// </summary>
        /// <param name="angebot">Das Angebot.</param>
        public AngebotPdf(Angebot angebot)
        {
            _angebot = angebot ?? throw new ArgumentException("Angebot ist Pflicht.");
        }

        public void Speichern(string pfad)
        {
            Document.Create(dokument => dokument.Page(seite =>
            {
                seite.Size(PageSizes.A4);
                seite.Margin(40);
                seite.DefaultTextStyle(stil => stil.FontSize(11));
                seite.Header().Element(c => PdfBausteine.Kopf(c, App.Firma));
                seite.Content().Column(InhaltBauen);
                seite.Footer().Element(c => PdfBausteine.Fuss(c, App.Firma, $"Dieses Angebot ist gültig bis {_angebot.GueltigBis:dd.MM.yyyy}."));
            })).GeneratePdf(pfad);
        }

        private void InhaltBauen(ColumnDescriptor spalte)
        {
            spalte.Spacing(8);
            spalte.Item().Text("Angebot").Bold().FontSize(20);
            spalte.Item().Text($"Angebotsnummer: {_angebot.Angebotsnummer}");
            spalte.Item().Text($"Datum: {_angebot.Datum:dd.MM.yyyy}");
            spalte.Item().Text($"Gültig bis: {_angebot.GueltigBis:dd.MM.yyyy}");
            spalte.Item().PaddingVertical(8).Text(PdfBausteine.Adresse(_angebot.Kunde));

            if (_angebot.PC != null && _angebot.Anzahl > 1)
                spalte.Item().Text($"{_angebot.Anzahl} × Konfiguration {_angebot.PC.Name}, Einzelpreis {_angebot.PC.Gesamtpreis:0.00} €, Gesamt {_angebot.Zwischensumme:0.00} €");

            spalte.Item().Element(PositionenTabelle);

            if (_angebot.RabattProzent > 0)
            {
                spalte.Item().Text($"Zwischensumme: {_angebot.Zwischensumme:0.00} €");
                spalte.Item().Text($"Rabatt {_angebot.RabattProzent:0.##} %: -{_angebot.Rabattbetrag:0.00} €");
            }

            spalte.Item().Text($"Gesamtpreis (inkl. 19 % MwSt): {_angebot.Bruttosumme:0.00} €").Bold();
            spalte.Item().Text($"Zahlungsart: {_angebot.Finanzierung}");

            if (_angebot.IstFinanzierung)
            {
                spalte.Item().Text($"Zinssatz: {_angebot.Jahreszins:0.##} % p. a.");
                spalte.Item().Text($"Laufzeit: {_angebot.LaufzeitMonate} Monate");
                spalte.Item().Text($"Monatliche Rate: {_angebot.MonatlicheRate:0.00} €");
                spalte.Item().Text($"Endpreis: {_angebot.Endpreis:0.00} €").Bold();
            }
        }

        private void PositionenTabelle(IContainer behaelter)
        {
            if (_angebot.PC == null)
                ArtikelTabelle(behaelter, _angebot.Artikelpositionen);
            else
                PcTabelle(behaelter, _angebot.PC);
        }

        private static void ArtikelTabelle(IContainer behaelter, IEnumerable<Artikelposition> positionen)
        {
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
                    kopf.Cell().Element(PdfBausteine.ZelleFormatieren).Text("Pos.").Bold();
                    kopf.Cell().Element(PdfBausteine.ZelleFormatieren).Text("Bezeichnung").Bold();
                    kopf.Cell().Element(PdfBausteine.ZelleFormatieren).AlignRight().Text("Menge").Bold();
                    kopf.Cell().Element(PdfBausteine.ZelleFormatieren).Text("Einzelpreis").Bold();
                    kopf.Cell().Element(PdfBausteine.ZelleFormatieren).AlignRight().Text("Summe").Bold();
                });

                int pos = 1;
                foreach (var position in positionen)
                {
                    tabelle.Cell().Element(PdfBausteine.ZelleFormatieren).Text(pos.ToString());
                    tabelle.Cell().Element(PdfBausteine.ZelleFormatieren).Text($"{position.Komponente.Hersteller} {position.Komponente.Modell}");
                    tabelle.Cell().Element(PdfBausteine.ZelleFormatieren).AlignRight().Text(position.Menge.ToString());
                    tabelle.Cell().Element(PdfBausteine.ZelleFormatieren).Text($"{position.Einzelpreis:0.00} €");
                    tabelle.Cell().Element(PdfBausteine.ZelleFormatieren).AlignRight().Text($"{position.Summe:0.00} €");
                    pos++;
                }
            });
        }

        private static void PcTabelle(IContainer behaelter, PC pc)
        {
            behaelter.Table(tabelle =>
            {
                tabelle.ColumnsDefinition(spalten =>
                {
                    spalten.RelativeColumn(4);
                    spalten.RelativeColumn(1);
                });

                tabelle.Header(kopf =>
                {
                    kopf.Cell().Element(PdfBausteine.ZelleFormatieren).Text("Bezeichnung").Bold();
                    kopf.Cell().Element(PdfBausteine.ZelleFormatieren).AlignRight().Text("Preis").Bold();
                });

                var komponenten = new (string, Komponente)[]
                {
                    ("Gehäuse", pc.Case),
                    ("CPU", pc.Cpu),
                    ("Mainboard", pc.Mainboard),
                    ("RAM", pc.Ram),
                    ("SSD", pc.Ssd),
                    ("Netzteil", pc.Netzteil)
                };

                foreach (var (typ, teil) in komponenten)
                {
                    tabelle.Cell().Element(PdfBausteine.ZelleFormatieren).Text($"{typ}: {teil.Hersteller} {teil.Modell}");
                    tabelle.Cell().Element(PdfBausteine.ZelleFormatieren).AlignRight().Text($"{teil.VerkaufsPreis:0.00} €");
                }

                tabelle.Cell().Element(PdfBausteine.ZelleFormatieren).Text("Montagepauschale");
                tabelle.Cell().Element(PdfBausteine.ZelleFormatieren).AlignRight().Text($"{pc.Montagepauschale:0.00} €");
            });
        }
    }
}
