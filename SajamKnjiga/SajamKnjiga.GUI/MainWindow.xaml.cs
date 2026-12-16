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
}