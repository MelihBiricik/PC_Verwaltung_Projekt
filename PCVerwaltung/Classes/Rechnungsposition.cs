namespace PCVerwaltung.Classes
{
    public class Rechnungsposition
    {
        public string Bezeichnung { get; }
        public decimal Preis { get; }

        public Rechnungsposition(string bezeichnung, decimal preis, bool erlaubeNegativ = false)
        {
            if (string.IsNullOrWhiteSpace(bezeichnung))
            {
                throw new ArgumentException("Bezeichnung ist Pflicht.");
            }

            if (!erlaubeNegativ && preis < 0)
            {
                throw new ArgumentException("Preis darf nicht negativ sein.");
            }

            Bezeichnung = bezeichnung.Trim();
            Preis = preis;
        }

        public override string ToString()
        {
            return $"{Bezeichnung}: {Preis:0.00} €";
        }
    }
}
