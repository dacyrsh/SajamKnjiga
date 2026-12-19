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
using System.Text.RegularExpressions;
using Core.DAO;
using Core.Models;

namespace WpfClient.Views
{
    /// <summary>
    /// Interaction logic for DodajPosetiocaWindow.xaml
    /// </summary>
    public partial class DodajPosetiocaWindow : Window
    {
        public DodajPosetiocaWindow()
        {
            InitializeComponent();
            AdresaDAO adresaDAO = new AdresaDAO();
            AdresaComboBox.ItemsSource = adresaDAO.GetAll();
        }
        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (!PotvrdiButton.IsEnabled)
                return;

            int idAdrese = (int)AdresaComboBox.SelectedValue;

            DateOnly datumRodjenja =
                DateOnly.FromDateTime(DatumRodjenjaDatePicker.SelectedDate.Value);

            int godinaClanstva = int.Parse(GodinaClanstvaTextBox.Text);

            TipStatusa status;

            if (((ComboBoxItem)StatusComboBox.SelectedItem).Content.ToString() == "Regular")
            {
                status = TipStatusa.Regular;
            }
            else
            {
                status = TipStatusa.Vip;
            }

            Posetilac noviPosetilac = new Posetilac(
                0,
                ImeTextBox.Text,
                PrezimeTextBox.Text,
                datumRodjenja,
                idAdrese,
                TelefonTextBox.Text,
                EmailTextBox.Text,
                ClanskaKartaTextBox.Text,
                godinaClanstva,
                status,
                0
            );
            PosetilacDAO posetilacDAO = new PosetilacDAO();

            posetilacDAO.Add(noviPosetilac);

            MessageBox.Show("Posetilac je uspesno dodat!");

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
    }
}
