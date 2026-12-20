using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Core.DAO;
using Core.Models;
using System.Text.RegularExpressions;
using WpfClient.Controllers;

namespace WpfClient.Views
{
    /// <summary>
    /// Interaction logic for IzmenaPosetiocaWindow.xaml
    /// </summary>
    public partial class IzmenaPosetiocaWindow : Window
    {
        private Posetilac _posetilac;
        private readonly PosetilacController _posetilacController;
        public IzmenaPosetiocaWindow(Posetilac posetilac, PosetilacController posetilacController)
        {
            InitializeComponent();
            _posetilac = posetilac;
            _posetilacController = posetilacController;

            ClanskaKartaTextBox.Text = posetilac.Clanska_karta;
            ImeTextBox.Text = posetilac.Ime;
            PrezimeTextBox.Text = posetilac.Prezime;

            DatumRodjenjaDatePicker.SelectedDate =posetilac.DatumRodjenja.ToDateTime(TimeOnly.MinValue);

            TelefonTextBox.Text = posetilac.Telefon;
            EmailTextBox.Text = posetilac.Email;
            GodinaClanstvaTextBox.Text = posetilac.Godina_clanstva.ToString();

            if (posetilac.Status == TipStatusa.Regular)
            {
                StatusComboBox.SelectedIndex = 0;
            }
            else
            {
                StatusComboBox.SelectedIndex = 1;
            }

            AdresaComboBox.ItemsSource = _posetilacController.GetSveAdrese();
            AdresaComboBox.SelectedValue = posetilac.IDAdrese;
            ProveriValidnost();
        }
        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (!PotvrdiButton.IsEnabled)
                return;
            Posetilac izmenjen = new Posetilac(
            _posetilac.Id,
            ImeTextBox.Text,
            PrezimeTextBox.Text,
            DateOnly.FromDateTime(DatumRodjenjaDatePicker.SelectedDate.Value),
            (int)AdresaComboBox.SelectedValue,
            TelefonTextBox.Text,
            EmailTextBox.Text,
            ClanskaKartaTextBox.Text,
            int.Parse(GodinaClanstvaTextBox.Text),
            StatusComboBox.SelectedIndex == 0
            ? TipStatusa.Regular
            : TipStatusa.Vip,
            _posetilac.Ocena_recenzija
            );

            // Cuvamo postojece veze
            izmenjen.Kupljene_knjige = new List<int>(_posetilac.Kupljene_knjige);
            izmenjen.Lista_zelja = new List<int>(_posetilac.Lista_zelja);

            if (!_posetilacController.Izmeni(izmenjen))
            {
                MessageBox.Show("Posetilac nije pronadjen!");
                return;
            }
            MessageBox.Show("Pokusaj izmene je zavrsen.");
            DialogResult = true;
        }
        private void Validacija_TextChanged(object sender, TextChangedEventArgs e)
        {
            ProveriValidnost();
        }

        private void Validacija_DateChanged(object sender, SelectionChangedEventArgs e)
        {
            ProveriValidnost();
        }

        private void Validacija_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ProveriValidnost();
        }
        private bool ValidanEmail(string email)
        {
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        private bool ValidanTelefon(string telefon)
        {
            return Regex.IsMatch(telefon, @"^\+?[0-9]{6,15}$");
        }
        private bool ValidanDatum()
        {
            if (!DatumRodjenjaDatePicker.SelectedDate.HasValue)
                return false;

            DateTime datum = DatumRodjenjaDatePicker.SelectedDate.Value;

            return datum.Date <= DateTime.Today;
        }

        private bool ValidnaGodinaClanstva()
        {
            if (!int.TryParse(GodinaClanstvaTextBox.Text, out int godina))
                return false;

            return godina >= 1900 && godina <= DateTime.Now.Year;
        }
        private void ProveriValidnost()
        {
            if (PotvrdiButton == null ||
                ClanskaKartaTextBox == null ||
                ImeTextBox == null ||
                PrezimeTextBox == null ||
                DatumRodjenjaDatePicker == null ||
                TelefonTextBox == null ||
                EmailTextBox == null ||
                StatusComboBox == null ||
                AdresaComboBox == null ||
                GodinaClanstvaTextBox == null)
            {
                return;
            }
            bool validno =
            !string.IsNullOrWhiteSpace(ClanskaKartaTextBox.Text) &&
            !string.IsNullOrWhiteSpace(ImeTextBox.Text) &&
            !string.IsNullOrWhiteSpace(PrezimeTextBox.Text) &&
            ValidanDatum() &&
            ValidanTelefon(TelefonTextBox.Text) &&
            ValidanEmail(EmailTextBox.Text) &&
            StatusComboBox.SelectedItem != null &&
            AdresaComboBox.SelectedItem != null &&
            ValidnaGodinaClanstva();

            PotvrdiButton.IsEnabled = validno;
        }
    }
}
