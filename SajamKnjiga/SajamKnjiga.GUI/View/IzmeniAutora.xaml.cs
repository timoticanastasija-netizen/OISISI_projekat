using System.Windows;
using SajamKnjiga.GUI.Controller;
using SajamKnjiga.GUI.DTO;

namespace SajamKnjiga.GUI.View;

public partial class IzmeniAutora : Window
{
    public AutorDTO IzmenjeniAutor { get; set; }
    private AutorController autorController;

    public IzmeniAutora(AutorController autorController, AutorDTO izabraniAutor)
    {
        InitializeComponent();
        DataContext = this;
        IzmenjeniAutor = new AutorDTO(izabraniAutor.toAutor());
        this.autorController = autorController;
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        autorController.UpdateAutor(IzmenjeniAutor.toAutor());
        Close();
    }

    private void Odustani_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}