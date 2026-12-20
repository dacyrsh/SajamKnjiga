using Core.DAO;
using Core.Models;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using Core.DAO;
using WpfClient.Controllers;
using WpfClient.Views;
using WpfClient.DTO;
using WpfClient.Views;
using System.Linq;

namespace WpfClient
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DispatcherTimer _timer;
        private readonly AutorController _autorController = new();

        private readonly KnjigaController _knjigaController = new();
        private readonly PosetilacController _posetilacController = new();

        // close
        public static readonly RoutedUICommand CloseCommand =
         new RoutedUICommand(
        "Close",
        "Close",
        typeof(MainWindow)
        );
        // new
        public static readonly RoutedUICommand NewCommand =
        new RoutedUICommand(
            "New",
            "New",
            typeof(MainWindow)
        );
        // save
        public static readonly RoutedUICommand SaveCommand =
        new RoutedUICommand(
        "Save",
        "Save",
        typeof(MainWindow)
        );
        //edit
        public static readonly RoutedUICommand EditCommand =
        new RoutedUICommand(
        "Edit",
        "Edit",
        typeof(MainWindow)
        );
        // delete
        public static readonly RoutedUICommand DeleteCommand =
        new RoutedUICommand(
        "Delete",
        "Delete",
        typeof(MainWindow)
    );
        // about
        public static readonly RoutedUICommand AboutCommand =
        new RoutedUICommand(
        "About",
        "About",
        typeof(MainWindow)
    );
        // posetioci
        public static readonly RoutedUICommand PosetiociCommand =
        new RoutedUICommand(
        "Posetioci",
        "Posetioci",
        typeof(MainWindow)
    );
        // autori
        public static readonly RoutedUICommand AutoriCommand =
        new RoutedUICommand(
        "Autori",
        "Autori",
        typeof(MainWindow)
    );
        // knjige
        public static readonly RoutedUICommand KnjigeCommand =
        new RoutedUICommand(
        "Knjige",
        "Knjige",
        typeof(MainWindow)
    );
        // izdavaci
        public static readonly RoutedUICommand IzdavaciCommand =
        new RoutedUICommand(
        "Izdavaci",
        "Izdavaci",
        typeof(MainWindow)
    );
        // pretraga
        public static readonly RoutedUICommand SearchCommand =
        new RoutedUICommand(
        "Search",
        "Search",
        typeof(MainWindow)
    );
        public MainWindow()
        {
            InitializeComponent();
            Width = SystemParameters.WorkArea.Width * 0.75;
            Height = SystemParameters.WorkArea.Height * 0.75;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            
            // Vreme
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += (sender, e) =>
            {
                DateTimeStatusText.Text = DateTime.Now.ToString("HH:mm:ss dd.MM.yyyy.");
            };
            _timer.Start();

            // Prikaz autora
            AutoriDataGrid.ItemsSource = _autorController.GetAll();

            // Prikaz knjiga
            KnjigeDataGrid.ItemsSource = _knjigaController.GetAll();
            // Prikaz posetilaca
            UcitajPosetioce();
        }
        private void Posetioci_Click(object sender, RoutedEventArgs e)
        {
            MainTabControl.SelectedIndex = 0;
        }

        private void Autori_Click(object sender, RoutedEventArgs e)
        {
            MainTabControl.SelectedIndex = 1;
        }

        private void Knjige_Click(object sender, RoutedEventArgs e)
        {
            MainTabControl.SelectedIndex = 2;
        }
        private void AboutCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            MessageBox.Show("Sajam knjiga\n" +
                "Verzija: 1.2\n\n" +
                "Aplikacija za upravljanje sajmom knjiga.\n\n" +
                "Autori:\n\n" +
                "Uros Medak\n" +
                "Student Fakulteta tehnickih nauka u Novom Sadu zainteresovan za programiranje i razvoj informacionih sistema.\n" +
                "Na projektu Sajam knjiga radio je na funkcionalnostima vezanim za autore, adrese i knjige.\n\n"+
                "Milica Savic\n" +
                "Studentkinja Fakulteta tehnickih nauka u Novom Sadu zainteresovana za razvoj softvera i rad sa bazama podataka.\n" +
                "Na projektu Sajam knjiga bavila se implementacijom funkcionalnosti za posetioce, izdavace i kupovine.\n" ,
                "About",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        }
        private void CloseCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            Close();
        }
        private void NewCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (MainTabControl.SelectedIndex == 0)
            {
                DodajPosetiocaWindow prozor =
                    new DodajPosetiocaWindow(_posetilacController);
                prozor.Owner = this;
                if (prozor.ShowDialog() == true)
                {
                   UcitajPosetioce();
                }
            }
            else if (MainTabControl.SelectedIndex == 1)
            {
                DodavanjeAutoraWindow prozor = new DodavanjeAutoraWindow(_autorController);
                prozor.Owner = this;

                if(prozor.ShowDialog() == true)
                {
                    AutoriDataGrid.Items.Refresh();
                }
            }
            else if (MainTabControl.SelectedIndex == 2)
            {
                DodavanjeKnjigeWindow prozor = new DodavanjeKnjigeWindow(_knjigaController);
                prozor.Owner = this;

                if(prozor.ShowDialog() == true)
                {
                    KnjigeDataGrid.Items.Refresh();
                }
            }
        }
        private void SaveCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            MessageBox.Show("Save komanda je pokrenuta.");
        }
        private void EditCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (MainTabControl.SelectedIndex == 0)
            {
                if (PosetiociDataGrid.SelectedItem is PosetilacDTO izabraniDTO)
                {
                    PosetilacDAO posetilacDAO = new PosetilacDAO();
                    Posetilac posetilac = posetilacDAO.GetById(izabraniDTO.Id);
                    if (posetilac != null)
                    {
                        IzmenaPosetiocaWindow prozor = new IzmenaPosetiocaWindow(posetilac, _posetilacController);
                        prozor.Owner = this;
                        if (prozor.ShowDialog() == true)
                        {
                            UcitajPosetioce();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Prvo izaberite posetioca iz tabele!");
                }
            }

            else if (MainTabControl.SelectedIndex == 1)
            {
                if (AutoriDataGrid.SelectedItem is Autor autor)
                {
                    IzmenaAutoraWindow prozor = new IzmenaAutoraWindow(_autorController, autor, _knjigaController);

                    prozor.Owner = this;

                    if (prozor.ShowDialog() == true)
                    {
                        AutoriDataGrid.Items.Refresh();
                    }
                }
                else
                {
                    MessageBox.Show("Morate prvo izabrati autora za izmenu! :c");
                }
            }
            else if (MainTabControl.SelectedIndex == 2)
            {
                MessageBox.Show("Izmena knjige");
            }
        }
        private void DeleteCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (MainTabControl.SelectedIndex == 0)
            {
                if (PosetiociDataGrid.SelectedItem is PosetilacDTO izabraniDTO)
                {
                    MessageBoxResult rezultat = MessageBox.Show(
                        $"Da li ste sigurni da zelite da obrisete posetioca {izabraniDTO.Ime} {izabraniDTO.Prezime}?",
                        "Potvrda brisanja",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning
                    );
                    if (rezultat == MessageBoxResult.Yes)
                    {
                        if (_posetilacController.Obrisi(izabraniDTO.Id))
                        {
                            UcitajPosetioce();

                            MessageBox.Show("Posetilac i njegove veze su uspesno obrisani!");
                        }
                        else
                        {
                            MessageBox.Show("Posetilac nije pronadjen!");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Prvo izaberite posetioca iz tabele!");
                }
            }
            else if (MainTabControl.SelectedIndex == 1)
            {
                if(AutoriDataGrid.SelectedItem is Autor autor)
                {
                    MessageBoxResult rezultat = MessageBox.Show(this, $"Da li ste sigurni da zelite da obrisete autora {autor.Ime} {autor.Prezime}?", "Brisanje autora"
                        , MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);

                    if(rezultat == MessageBoxResult.Yes)
                    {
                        if(_autorController.Obrisi(autor.Id, _knjigaController))
                        {
                            AutoriDataGrid.Items.Refresh();
                            KnjigeDataGrid.Items.Refresh();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Prvo morate izabrati kog autora zelite da obrisete! :c");
                }
            }
            else if (MainTabControl.SelectedIndex == 2)
            {
                if(KnjigeDataGrid.SelectedItem is Knjiga knjiga)
                {
                    MessageBoxResult rezultat = MessageBox.Show(this, $"Da li ste sigurni da zelite da obrisete knjigu {knjiga.Naziv}?", "Brisanje knjige"
                        , MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);

                    if (rezultat == MessageBoxResult.Yes)
                    {
                        if (_knjigaController.Obrisi(knjiga.Id, _autorController))
                        {
                            AutoriDataGrid.Items.Refresh();
                            KnjigeDataGrid.Items.Refresh();
                            UcitajPosetioce();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Morate prvo izabrati knjigu koju zelite obrisati!");
                }
            }
        }
        private void Izdavaci_Click(object sender, RoutedEventArgs e)
        {
            IzdavaciWindow prozor = new IzdavaciWindow();

            prozor.Owner = this;
            prozor.Show();
        }

        private void MainTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(MainTabControl.SelectedItem is TabItem selectedTab)
            {
                ApplicationStatusText.Text = $"Sajam knjiga - {selectedTab.Header}";
            }
        }
        private void SearchCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            string tekst = SearchTextBox.Text;
            MessageBox.Show($"Pretraga: {tekst}");
        }
        private void UcitajPosetioce()
        {
            List<PosetilacDTO> posetiociDTO = new List<PosetilacDTO>();

            foreach (var posetilac in _posetilacController.GetAll())
            {
                var adresa = _posetilacController.GetAdresa(posetilac.IDAdrese);
                PosetilacDTO dto = new PosetilacDTO(posetilac, adresa);
                posetiociDTO.Add(dto);
            }
            PosetiociDataGrid.ItemsSource = posetiociDTO;
        }
        private void PosetiociCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            MainTabControl.SelectedIndex = 0;
        }
        private void AutoriCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            MainTabControl.SelectedIndex = 1;
        }
        private void KnjigeCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            MainTabControl.SelectedIndex = 2;
        }
        private void IzdavaciCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            IzdavaciWindow prozor = new IzdavaciWindow();
            prozor.Owner = this;
            prozor.Show();
        }
    }
}