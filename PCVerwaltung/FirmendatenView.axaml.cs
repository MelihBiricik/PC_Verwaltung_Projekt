using Avalonia.Controls;
using Avalonia.Interactivity;
using PCVerwaltung.Classes;
using System;
using System.Globalization;

namespace PCVerwaltung
{
    public partial class FirmendatenView : UserControl
    {
        public FirmendatenView()
        {
            InitializeComponent();
            FelderBefuellen();
        }

        private void FelderBefuellen()
        {
            txtName.Text = App.Firma.Name;
            txtStrasse.Text = App.Firma.Strasse;
            txtPlz.Text = App.Firma.Plz;
            txtOrt.Text = App.Firma.Ort;
            txtSteuernummer.Text = App.Firma.Steuernummer;
            txtIban.Text = App.Firma.Iban;
            txtBank.Text = App.Firma.Bank;
            txtEmail.Text = App.Firma.Email;
            txtTelefon.Text = App.Firma.Telefon;
            txtZahlungsziel.Text = App.Firma.ZahlungszielTage.ToString(CultureInfo.InvariantCulture);
        }

        private async void BeimSpeichernKlick(object? sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtZahlungsziel.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int tage))
            {
                await Dialogs.ShowMessage(this, "Firmendaten", "Bitte ein Zahlungsziel in ganzen Tagen angeben.");
                return;
            }

            try
            {
                App.Firma = new Firma(
                    txtName.Text ?? "",
                    txtStrasse.Text ?? "",
                    txtPlz.Text ?? "",
                    txtOrt.Text ?? "",
                    tage,
                    txtSteuernummer.Text ?? "",
                    txtIban.Text ?? "",
                    txtBank.Text ?? "",
                    txtEmail.Text ?? "",
                    txtTelefon.Text ?? ""
                );
            }
            catch (ArgumentException ex)
            {
                await Dialogs.ShowMessage(this, "Firmendaten", ex.Message);
                return;
            }

            FelderBefuellen();
            await Dialogs.ShowMessage(this, "Firmendaten", "Firmendaten gespeichert.");
        }
    }
}
