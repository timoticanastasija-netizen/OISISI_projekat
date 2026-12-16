using System.Windows;
using SajamKnjiga.GUI.Controller;
using SajamKnjiga.GUI.DTO;

namespace SajamKnjiga.GUI.View;

public partial class DodajAutora : Window
{
    public AutorDTO NoviAutor { get; set; }
    private AutorController autorController;

    public DodajAutora(AutorController autorController)
    {
        InitializeComponent();
        DataContext = this;
        NoviAutor = new AutorDTO();
        this.autorController = autorController;
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        autorController.AddAutor(NoviAutor.toAutor());
        Close();
    }

    private void Odustani_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}