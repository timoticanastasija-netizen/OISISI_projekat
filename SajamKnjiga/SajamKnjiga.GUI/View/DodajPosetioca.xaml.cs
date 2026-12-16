using System.Windows;
using SajamKnjiga.GUI.Controller;
using SajamKnjiga.GUI.DTO;

namespace SajamKnjiga.GUI.View;

public partial class DodajPosetioca : Window
{
    public PosetilacDTO NoviPosetilac { get; set; }
    private PosetilacController posetilacController;

    public DodajPosetioca(PosetilacController posetilacController)
    {
        InitializeComponent();
        DataContext = this;
        NoviPosetilac = new PosetilacDTO();
        this.posetilacController = posetilacController;
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        if (posetilacController.PostojiBrojKarte(NoviPosetilac.BrojClanskeKarte, NoviPosetilac.Id))
        {
            MessageBox.Show("Posetilac sa tim brojem članske karte već postoji.");
            return;
        }
        posetilacController.AddPosetilac(NoviPosetilac.toPosetilac());
        Close();
    }

    private void Odustani_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}