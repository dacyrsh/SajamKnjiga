using Core.DAO;
using Core.Models;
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
using WpfClient.Controllers;
using System.Globalization;

namespace WpfClient.Views
{
    /// <summary>
    /// Interaction logic for IzmenaKnjigeWindow.xaml
    /// </summary>
    public partial class IzmenaKnjigeWindow : Window
    {
        private readonly Knjiga _knjiga;
        private readonly KnjigaController _knjigaController;
        public IzmenaKnjigeWindow(Knjiga knjiga, KnjigaController knjigaController)
        {
            InitializeComponent();

            _knjiga = knjiga;
            _knjigaController = knjigaController;

            ISBNTextBox.Text = knjiga.ISBN1;
            NazivTextBox.Text = knjiga.Naziv;
            ZanrTextBox.Text = knjiga.Zanr;
            GodinaTextBox.Text = knjiga.Godina_izdanja.ToString();
            CenaTextBox.Text = knjiga.Cena.ToString();
            BrojStranaTextBox.Text = knjiga.Br_strana.ToString();

            IzdavacDAO izdavacDAO = new IzdavacDAO();
            IzdavacComboBox.ItemsSource = izdavacDAO.GetAll();
            IzdavacComboBox.SelectedValue = knjiga.IDIzdavaca;
            ProveriValidnost();
        }
        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(GodinaTextBox.Text, out int godina) ||
        !double.TryParse(CenaTextBox.Text, out double cena) ||
        !int.TryParse(BrojStranaTextBox.Text, out int brojStrana) ||
        godina <= 0 || cena <= 0 || brojStrana <= 0)
            {
                MessageBox.Show("Unesite ispravne podatke.");
                return;
            }

            Knjiga izmenjenaKnjiga = new Knjiga
            {
                Id = _knjiga.Id,
                ISBN1 = ISBNTextBox.Text.Trim(),
                Naziv = NazivTextBox.Text.Trim(),
                Zanr = ZanrTextBox.Text.Trim(),
                Godina_izdanja = godina,
                Cena = cena,
                Br_strana = brojStrana,
                IDIzdavaca = IzdavacComboBox.SelectedValue is int idIzdavaca
                    ? idIzdavaca
                    : _knjiga.IDIzdavaca
            };

            bool uspesno = _knjigaController.Izmeni(izmenjenaKnjiga);

            if (!uspesno)
            {
                MessageBox.Show(
                    "Izmena nije uspela. Proverite da li već postoji knjiga sa istim ISBN-om.",
                    "Greška",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            DialogResult = true;
        }
        private void Validacija_TextChanged(object sender, TextChangedEventArgs e)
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
                ISBNTextBox == null ||
                NazivTextBox == null ||
                ZanrTextBox == null ||
                GodinaTextBox == null ||
                CenaTextBox == null ||
                BrojStranaTextBox == null ||
                IzdavacComboBox == null)
            {
                return;
            }

            bool validno =
                !string.IsNullOrWhiteSpace(ISBNTextBox.Text) &&
                !string.IsNullOrWhiteSpace(NazivTextBox.Text) &&
                !string.IsNullOrWhiteSpace(ZanrTextBox.Text) &&
                int.TryParse(GodinaTextBox.Text, out int godina) &&
                godina > 0 &&
                double.TryParse(CenaTextBox.Text, out double cena) &&
                cena > 0 &&
                int.TryParse(BrojStranaTextBox.Text, out int brojStrana) &&
                brojStrana > 0 &&
                IzdavacComboBox.SelectedItem != null;

            PotvrdiButton.IsEnabled = validno;
        }
    }
}
