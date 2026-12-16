using System.Windows;
using SajamKnjiga.GUI.Controller;
using SajamKnjiga.GUI.DTO;

namespace SajamKnjiga.GUI.View;

public partial class DodajKnjigu : Window
{
    public KnjigaDTO NovaKnjiga { get; set; }
    private KnjigaController knjigaController;

    public DodajKnjigu(KnjigaController knjigaController)
    {
        InitializeComponent();
        DataContext = this;
        NovaKnjiga = new KnjigaDTO();
        this.knjigaController = knjigaController;
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        knjigaController.AddKnjiga(NovaKnjiga.toKnjiga());
        Close();
    }

    private void Odustani_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}