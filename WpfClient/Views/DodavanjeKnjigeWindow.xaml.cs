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
using Core.Models;
using WpfClient.Controllers;
using WpfClient.Views;

namespace WpfClient.Views
{
    /// <summary>
    /// Interaction logic for DodavanjeKnjigeWindow.xaml
    /// </summary>
    public partial class DodavanjeKnjigeWindow : Window
    {

        private readonly KnjigaController _controller;

        public DodavanjeKnjigeWindow(KnjigaController controler)
        {
            _controller = controler; 
            InitializeComponent();
        }

        private void Unos_Promenjen(object sender, TextChangedEventArgs e)
        {
            ValidirajFormu();
        }

        private bool ValidiranTekst(string tekst)
        {
            return !string.IsNullOrWhiteSpace(tekst) && !tekst.Contains('|') && !tekst.Contains('\n') && !tekst.Contains('\r');
        }

        private bool TryParseCena(out double cena)
        {
            string tekst = CenaTextBox.Text.Trim().Replace(',', '.');

            return double.TryParse(tekst, out cena);
        }

        private void ValidirajFormu()
        {
            if (!IsLoaded)
                return;

            PotvrdiButton.IsEnabled = ValidiranTekst(ISBNTextBox.Text) && !_controller.PostojiISBN(ISBNTextBox.Text) &&
                ValidiranTekst(NazivTextBox.Text) &&
                ValidiranTekst(ZanrTextBox.Text) &&
                int.TryParse(GodinaTextBox.Text, out int godina) && godina > 0 && godina <= DateTime.Today.Year &&
                TryParseCena(out double cena) && cena > 0 &&
                int.TryParse(BrojStranaTextBox.Text, out int br_strana) && br_strana > 0;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            ValidirajFormu();

            if (!PotvrdiButton.IsEnabled)
                return;

            TryParseCena(out double cena);

            Knjiga knjiga = new Knjiga
            {
                ISBN1 = ISBNTextBox.Text,
                Naziv = NazivTextBox.Text,
                Zanr = ZanrTextBox.Text,
                Godina_izdanja = int.Parse(GodinaTextBox.Text),
                Cena = cena,
                Br_strana = int.Parse(BrojStranaTextBox.Text)
            };

            _controller.Dodaj(knjiga);

            DialogResult = true;
        }
    }
}
