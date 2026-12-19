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

namespace WpfClient
{
    /// <summary>
    /// Interaction logic for IzdavaciWindow.xaml
    /// </summary>
    public partial class IzdavaciWindow : Window
    {
        public IzdavaciWindow()
        {
            InitializeComponent();
        }
        private void Zatvori_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
