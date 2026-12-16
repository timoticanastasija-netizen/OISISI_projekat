using System.Windows;
using SajamKnjiga.GUI.Controller;
using SajamKnjiga.GUI.DTO;

namespace SajamKnjiga.GUI.View;

public partial class IzmeniKnjigu : Window
{
    public KnjigaDTO IzmenjenaKnjiga { get; set; }
    private KnjigaController knjigaController;

    public IzmeniKnjigu(KnjigaController knjigaController, KnjigaDTO izabranaKnjiga)
    {
        InitializeComponent();
        DataContext = this;
        IzmenjenaKnjiga = new KnjigaDTO(izabranaKnjiga.toKnjiga());
        this.knjigaController = knjigaController;
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        knjigaController.UpdateKnjiga(IzmenjenaKnjiga.toKnjiga());
        Close();
    }

    private void Odustani_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}