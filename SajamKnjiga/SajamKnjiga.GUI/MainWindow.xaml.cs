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
using System.Collections.ObjectModel;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.GUI.Controller;
using SajamKnjiga.GUI.DTO;
using SajamKnjiga.Core.Model;
using SajamKnjiga.GUI.View;
using System.Windows.Threading;

namespace SajamKnjiga.GUI;

public partial class MainWindow : Window, IObserver
{
    public ObservableCollection<AutorDTO> Autori { get; set; }
    public AutorDTO? SelectedAutor { get; set; }
    public AutorController autorController { get; set; }

    public ObservableCollection<KnjigaDTO> Knjige { get; set; }
    public KnjigaDTO? SelectedKnjiga { get; set; }
    public KnjigaController knjigaController { get; set; }

    public ObservableCollection<PosetilacDTO> Posetioci { get; set; }
    public PosetilacDTO? SelectedPosetilac { get; set; }
    public PosetilacController posetilacController { get; set; }

    public MainWindow()
    {
        InitializeComponent();
        Width = SystemParameters.PrimaryScreenWidth * 0.75;
        Height = SystemParameters.PrimaryScreenHeight * 0.75;
        DataContext = this;

        Kontroleri kontroleri = new Kontroleri();

        Autori = new ObservableCollection<AutorDTO>();
        autorController = kontroleri.AutorController;
        autorController.Subscribe(this);

        Knjige = new ObservableCollection<KnjigaDTO>();
        knjigaController = kontroleri.KnjigaController;
        knjigaController.Subscribe(this);


        Posetioci = new ObservableCollection<PosetilacDTO>();
        posetilacController = kontroleri.PosetilacController;
        posetilacController.Subscribe(this);

        // sat u status baru se osvezava svake sekunde
        DispatcherTimer tajmer = new DispatcherTimer();
        tajmer.Interval = TimeSpan.FromSeconds(1);
        tajmer.Tick += Tajmer_Tick;
        tajmer.Start();
        OsveziVreme();

        Update();
    }

    public void Update()
    {
        Autori.Clear();
        foreach (Autor autor in autorController.GetAllAutori())
        {
            Autori.Add(new AutorDTO(autor));
        }

        Knjige.Clear();
        foreach (Knjiga knjiga in knjigaController.GetAllKnjige())
        {
            Knjige.Add(new KnjigaDTO(knjiga));
        }
        
        Posetioci.Clear();
        foreach (Posetilac posetilac in posetilacController.GetAllPosetioci())
        {
            Posetioci.Add(new PosetilacDTO(posetilac));
        }
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {

        if (Tabovi.SelectedIndex == 0)
        {
            DodajPosetioca dijalog = new DodajPosetioca(posetilacController);
            dijalog.Owner = this;
            dijalog.ShowDialog();
        }

        if (Tabovi.SelectedIndex == 1)
        {
            DodajAutora dijalog = new DodajAutora(autorController);
            dijalog.Owner = this;
            dijalog.ShowDialog();
        }
        if (Tabovi.SelectedIndex == 2)
        {
            DodajKnjigu dijalog = new DodajKnjigu(knjigaController);
            dijalog.Owner = this;
            dijalog.ShowDialog();
        }
    }

    private void Edit_Click(object sender, RoutedEventArgs e)
    {

        if (Tabovi.SelectedIndex == 0)
        {
            if (SelectedPosetilac == null)
            {
                MessageBox.Show("Molim Vas izaberite posetioca kog želite da izmenite");
                return;
            }

            IzmeniPosetioca dijalog = new IzmeniPosetioca(posetilacController, SelectedPosetilac);
            dijalog.Owner = this;
            dijalog.ShowDialog();
        }

        if (Tabovi.SelectedIndex == 1)
        {
            if (SelectedAutor == null)
            {
                MessageBox.Show("Molim Vas izaberite autora kog želite da izmenite");
                return;
            }

            IzmeniAutora dijalog = new IzmeniAutora(autorController, SelectedAutor);
            dijalog.Owner = this;
            dijalog.ShowDialog();
        }
                if (Tabovi.SelectedIndex == 2)
        {
            if (SelectedKnjiga == null)
            {
                MessageBox.Show("Molim Vas izaberite knjigu koju želite da izmenite");
                return;
            }

            IzmeniKnjigu dijalog = new IzmeniKnjigu(knjigaController, SelectedKnjiga);
            dijalog.Owner = this;
            dijalog.ShowDialog();
        }
    }

    private void Search_Click(object sender, RoutedEventArgs e)
    {
        //bice
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {

        if (Tabovi.SelectedIndex == 0)
        {
            if (SelectedPosetilac == null)
            {
                MessageBox.Show("Molim Vas izaberite posetioca kog želite da obrišete");
                return;
            }

            MessageBoxResult rezultat = MessageBox.Show(
                "Da li ste sigurni da želite da obrišete posetioca " + SelectedPosetilac.Ime + " " + SelectedPosetilac.Prezime + "?",
                "Brisanje posetioca",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (rezultat == MessageBoxResult.Yes)
            {
                posetilacController.DeletePosetilac(SelectedPosetilac.Id);
            }
        }

        if (Tabovi.SelectedIndex == 1)
        {
            if (SelectedAutor == null)
            {
                MessageBox.Show("Molim Vas izaberite autora kog želite da obrišete");
                return;
            }

            MessageBoxResult rezultat = MessageBox.Show(
                "Da li ste sigurni da želite da obrišete autora " + SelectedAutor.Ime + " " + SelectedAutor.Prezime + "?",
                "Brisanje autora",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (rezultat == MessageBoxResult.Yes)
            {
                autorController.DeleteAutor(SelectedAutor.Id);
            }
        }
        else if (Tabovi.SelectedIndex == 2)
        {
            if (SelectedKnjiga == null)
            {
                MessageBox.Show("Molim Vas izaberite knjigu koju želite da obrišete");
                return;
            }

            MessageBoxResult rezultat = MessageBox.Show(
                "Da li ste sigurni da želite da obrišete knjigu " + SelectedKnjiga.Naziv + "?",
                "Brisanje knjige",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (rezultat == MessageBoxResult.Yes)
            {
                knjigaController.DeleteKnjiga(SelectedKnjiga.Id);
            }
        }
    }

    // ===== Meni (File, Edit, Help) =====

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        // DAO klase upisuju u fajl odmah posle svake promene, pa je sve vec sacuvano
        MessageBox.Show("Svi podaci su sačuvani.", "Save");
    }

    private void OpenPosetioci_Click(object sender, RoutedEventArgs e)
    {
        Tabovi.SelectedIndex = 0;
    }

    private void OpenAutori_Click(object sender, RoutedEventArgs e)
    {
        Tabovi.SelectedIndex = 1;
    }

    private void OpenKnjige_Click(object sender, RoutedEventArgs e)
    {
        Tabovi.SelectedIndex = 2;
    }

    private void OpenIzdavaci_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Prozor za upravljanje izdavačima biće dodat u finalnoj verziji.", "Izdavači");
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void About_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show(
            "Sajam knjiga, verzija 1.0\n" +
            "Informacioni sistem uprave sajma knjiga, namenjen referentu sajma.\n\n" +
            "Lidija Vidic, RA213/2025\n" +
            "Studentkinja Fakulteta tehničkih nauka u Novom Sadu.\n\n" +
            "Anastasija Timotic, RA194/2023\n" +
            "Studentkinja Fakulteta tehničkih nauka u Novom Sadu.",
            "About");
    }

    // Precice na tastaturi za stavke menija
    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.F1)
        {
            About_Click(sender, e);
        }
        else if (Keyboard.Modifiers == ModifierKeys.Control)
        {
            switch (e.Key)
            {
                case Key.N: Add_Click(sender, e); break;
                case Key.S: Save_Click(sender, e); break;
                case Key.E: Edit_Click(sender, e); break;
                case Key.D: Delete_Click(sender, e); break;
                case Key.Q: Close_Click(sender, e); break;
                case Key.D1: OpenPosetioci_Click(sender, e); break;
                case Key.D2: OpenAutori_Click(sender, e); break;
                case Key.D3: OpenKnjige_Click(sender, e); break;
                case Key.D4: OpenIzdavaci_Click(sender, e); break;
                default: return;
            }
            e.Handled = true;
        }
    }


    // ===== Status bar =====

    private void Tajmer_Tick(object? sender, EventArgs e)
    {
        OsveziVreme();
    }

    private void OsveziVreme()
    {
        StatusVreme.Text = DateTime.Now.ToString("HH:mm  dd.MM.yyyy.");
    }

    private void Tabovi_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // i klik na red u tabeli salje ovaj dogadjaj, pa reagujemo samo na promenu taba
        if (e.Source != Tabovi || StatusNaziv == null)
            return;

        TabItem tab = (TabItem)Tabovi.SelectedItem;
        StatusNaziv.Text = "Sajam knjiga - " + tab.Header;
    }

}