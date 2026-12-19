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
        }
        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Dodavanje posetioca");
        }
    }
}
