using Core.Models;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfClient.Controllers;

namespace WpfClient.Views
{
    /// <summary>
    /// Interaction logic for DodavanjeAutoraWindow.xaml
    /// </summary>
    public partial class DodavanjeAutoraWindow : Window
    {
        private readonly AutorController _controller;

        public DodavanjeAutoraWindow(AutorController controller)
        {
            _controller = controller;
            InitializeComponent();
            DatumDatePicker.DisplayDateEnd = DateTime.Today;
        }

        private void Datum_Promenjen(object sender, SelectionChangedEventArgs e)
        {
            ValidirajFormu();
        }

        private void Unos_Promenjen(object sender, TextChangedEventArgs e)
        {
            ValidirajFormu();
        }

        private bool ValidiranTekst(string tekst)
        {
            return !string.IsNullOrWhiteSpace(tekst) && !tekst.Contains('|') && !tekst.Contains('\n') && !tekst.Contains('\r');
        }

        private void ValidirajFormu()
        {
            if (!IsLoaded)
                return;

            PotvrdiButton.IsEnabled =
                ValidiranTekst(ImeTextBox.Text) &&
                ValidiranTekst(PrezimeTextBox.Text) &&
                DatumDatePicker.SelectedDate.HasValue &&
                ValidiranTekst(TelefonTextBox.Text) &&
                ValidiranTekst(EmailTextBox.Text) &&
                MailAddress.TryCreate(EmailTextBox.Text, out _) &&
                ValidiranTekst(LicnaKartaTextBox.Text) &&
                LicnaKartaTextBox.Text.All(char.IsDigit) &&
                !_controller.PostojiLicna(LicnaKartaTextBox.Text) &&
                int.TryParse(IskustvoTextBox.Text, out int godine) &&
                godine >= 0 &&
                ValidiranTekst(UlicaTextBox.Text) &&
                ValidiranTekst(BrojTextBox.Text) &&
                ValidiranTekst(GradTextBox.Text) &&
                ValidiranTekst(DrzavaTextBox.Text);
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            ValidirajFormu();

            if(!PotvrdiButton.IsEnabled)
            {
                return;
            }

            Adresa adresa = new Adresa(UlicaTextBox.Text.Trim(), BrojTextBox.Text.Trim(), GradTextBox.Text.Trim(), DrzavaTextBox.Text.Trim(), 0);
            Autor autor = new Autor
            {
                Ime = ImeTextBox.Text.Trim(),
                Prezime = PrezimeTextBox.Text.Trim(),
                Datum = DateOnly.FromDateTime(DatumDatePicker.SelectedDate.Value),
                Telefon = TelefonTextBox.Text.Trim(),
                Email = EmailTextBox.Text.Trim(),
                Licna_karta = LicnaKartaTextBox.Text.Trim(),
                Godine_iskustva = int.Parse(IskustvoTextBox.Text)
            };

            _controller.Dodaj(autor, adresa);

            DialogResult = true;
        }

    }
}
