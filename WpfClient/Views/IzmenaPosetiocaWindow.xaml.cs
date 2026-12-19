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

namespace WpfClient.Views
{
    /// <summary>
    /// Interaction logic for IzmenaPosetiocaWindow.xaml
    /// </summary>
    public partial class IzmenaPosetiocaWindow : Window
    {
        private Posetilac _posetilac;
        public IzmenaPosetiocaWindow(Posetilac posetilac)
        {
            InitializeComponent();
            _posetilac = posetilac;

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

            AdresaDAO adresaDAO = new AdresaDAO();
            AdresaComboBox.ItemsSource = adresaDAO.GetAll();
            AdresaComboBox.SelectedValue = posetilac.IDAdrese;
        }
        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Izmena posetioca");
        }
    }
}
