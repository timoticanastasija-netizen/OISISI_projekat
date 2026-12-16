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
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.GUI.Controller;
using SajamKnjiga.GUI.DTO;
using SajamKnjiga.Core.Model;
using SajamKnjiga.GUI.View;

namespace SajamKnjiga.GUI;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window, IObserver
{
    public ObservableCollection<AutorDTO> Autori { get; set; }
    public AutorDTO? SelectedAutor { get; set; }
    public AutorController autorController { get; set; }

    public MainWindow()
    {
        InitializeComponent();
        Width= SystemParameters.PrimaryScreenWidth*0.75;
        Height= SystemParameters.PrimaryScreenHeight*0.75;
        DataContext = this;
        Kontroleri kontroleri = new Kontroleri();
        Autori = new ObservableCollection<AutorDTO>();
        autorController = kontroleri.AutorController;
        autorController.Subscribe(this);
        Update();
    }
    public void Update()
    {
        Autori.Clear();
        foreach (Autor autor in autorController.GetAllAutori())
        {
            Autori.Add(new AutorDTO(autor));
        }
    }
    private void Add_Click(object sender, RoutedEventArgs e)
    {
        DodajAutora dijalog = new DodajAutora(autorController);
        dijalog.Owner = this;
        dijalog.ShowDialog();
    }
    private void Edit_Click(object sender, RoutedEventArgs e)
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
    private void Search_Click(object sender, RoutedEventArgs e)
    {
        //bice
    }
    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedAutor == null)
        {
            MessageBox.Show("Molim Vas izaberite autora kog zelite da obrisete");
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

}