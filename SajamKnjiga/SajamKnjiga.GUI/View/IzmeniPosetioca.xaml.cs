using System.Windows;
using SajamKnjiga.GUI.Controller;
using SajamKnjiga.GUI.DTO;

namespace SajamKnjiga.GUI.View;

public partial class IzmeniPosetioca : Window
{
    public PosetilacDTO IzmenjeniPosetilac { get; set; }
    private PosetilacController posetilacController;

    public IzmeniPosetioca(PosetilacController posetilacController, PosetilacDTO izabraniPosetilac)
    {
        InitializeComponent();
        DataContext = this;
        // kopija, da se tabela ne menja dok korisnik ne klikne Potvrdi
        IzmenjeniPosetilac = new PosetilacDTO(izabraniPosetilac.toPosetilac());
        this.posetilacController = posetilacController;
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        if (posetilacController.PostojiBrojKarte(IzmenjeniPosetilac.BrojClanskeKarte, IzmenjeniPosetilac.Id))
        {
            MessageBox.Show("Posetilac sa tim brojem članske karte već postoji.");
            return;
        }
        posetilacController.UpdatePosetilac(IzmenjeniPosetilac.toPosetilac());
        Close();
    }

    private void Odustani_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
