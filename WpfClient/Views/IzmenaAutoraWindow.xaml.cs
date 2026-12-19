using System;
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
    /// Interaction logic for IzmenaAutoraWindow.xaml
    /// </summary>
    public partial class IzmenaAutoraWindow : Window
    {
        private readonly AutorController _controller;
        private readonly Autor _autor;

        public IzmenaAutoraWindow(AutorController controller, Autor autor, KnjigaController knjigaController)
        {
            _controller = controller;
            _autor = autor;
            InitializeComponent();
            DatumDatePicker.DisplayDateEnd = DateTime.Today;

            PopuniFormu();

            KnjigeAutoraDataGrid.ItemsSource = knjigaController.GetKnjigeAutora(_autor);


            Loaded += (sender, e) => ValidirajFormu();

        }

        private void PopuniFormu()
        {
            ImeTextBox.Text = _autor.Ime;
            PrezimeTextBox.Text = _autor.Prezime;
            DatumDatePicker.SelectedDate = _autor.Datum.ToDateTime(TimeOnly.MinValue);
            TelefonTextBox.Text = _autor.Telefon;
            EmailTextBox.Text = _autor.Email;
            LicnaKartaTextBox.Text = _autor.Licna_karta;
            IskustvoTextBox.Text = _autor.Godine_iskustva.ToString();
            Adresa? adresa = _controller.GetAdresa(_autor.IDAdrese);

            if (adresa != null)
            {
                UlicaTextBox.Text = adresa.Ulica;
                BrojTextBox.Text = adresa.Broj;
                GradTextBox.Text = adresa.Grad;
                DrzavaTextBox.Text = adresa.Drzava;
            }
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

        private bool PraznaAdresa()
        {
            return string.IsNullOrWhiteSpace(UlicaTextBox.Text) &&
                    string.IsNullOrWhiteSpace(BrojTextBox.Text) &&
                    string.IsNullOrWhiteSpace(GradTextBox.Text) &&
                    string.IsNullOrWhiteSpace(DrzavaTextBox.Text);
        }

        private bool ValidnaAdresa()
        {
            if (PraznaAdresa())
                return true;

            return ValidiranTekst(UlicaTextBox.Text) &&
                   ValidiranTekst(BrojTextBox.Text) &&
                   ValidiranTekst(GradTextBox.Text) &&
                   ValidiranTekst(DrzavaTextBox.Text); 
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
                !_controller.PostojiLicna(LicnaKartaTextBox.Text, _autor.Id) &&
                int.TryParse(IskustvoTextBox.Text, out int godine) &&
                godine >= 0 &&
                ValidnaAdresa();
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            ValidirajFormu();

            if (!PotvrdiButton.IsEnabled)
            {
                return;
            }

            Adresa? adresa = null;

            if (!PraznaAdresa())
            {
                adresa = new Adresa(UlicaTextBox.Text.Trim(), BrojTextBox.Text.Trim(), GradTextBox.Text.Trim(), DrzavaTextBox.Text.Trim(), 0);
            }
            Autor autor = new Autor
            {
                Id = _autor.Id,
                Ime = ImeTextBox.Text.Trim(),
                Prezime = PrezimeTextBox.Text.Trim(),
                Datum = DateOnly.FromDateTime(DatumDatePicker.SelectedDate.Value),
                Telefon = TelefonTextBox.Text.Trim(),
                Email = EmailTextBox.Text.Trim(),
                Licna_karta = LicnaKartaTextBox.Text.Trim(),
                Godine_iskustva = int.Parse(IskustvoTextBox.Text)
            };

            if(_controller.Izmeni(autor, adresa))
            {
                DialogResult = true;
            }
            else
            {
                MessageBox.Show("Izmena autora nije uspela.");
            }
        }

    }
}
