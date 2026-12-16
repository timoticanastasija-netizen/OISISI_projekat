using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Model;
using SajamKnjiga.Core.Observer;

namespace SajamKnjiga.GUI.Controller;

// po uzoru na vezbe 7 (MVCExample)
public class PosetilacController
{
    private readonly PosetilacDAO _posetilacDAO;
    private readonly KupovinaDAO _kupovinaDAO;
    private readonly ListaZeljaDAO _listaZeljaDAO;

    public PosetilacController(PosetilacDAO posetilacDAO, KupovinaDAO kupovinaDAO, ListaZeljaDAO listaZeljaDAO)
    {
        _posetilacDAO = posetilacDAO;
        _kupovinaDAO = kupovinaDAO;
        _listaZeljaDAO = listaZeljaDAO;
    }

    public List<Posetilac> GetAllPosetioci()
    {
        return _posetilacDAO.NadjiSvePosetioce();
    }

    public void AddPosetilac(Posetilac posetilac)
    {
        _posetilacDAO.DodajPosetioca(posetilac);
    }

    public void UpdatePosetilac(Posetilac posetilac)
    {
        _posetilacDAO.IzmeniPosetioca(posetilac);
    }

    // Referencijalni integritet (isto kao u konzoli): uz posetioca se brisu njegove kupovine i lista zelja
    public void DeletePosetilac(int posetilacId)
    {
        Posetilac? posetilac = _posetilacDAO.NadjiPosetiocaPoId(posetilacId);
        if (posetilac is null)
            return;

        foreach (Kupovina kupovina in posetilac.Kupovine)
        {
            kupovina.Knjiga?.Kupci.Remove(posetilac);
        }
        _kupovinaDAO.ObrisiKupovinePosetioca(posetilac.Id);
        _listaZeljaDAO.UkloniSveStavkeZaPosetioca(posetilac);
        _posetilacDAO.ObrisiPosetioca(posetilac.Id);
    }

    // Broj clanske karte mora biti jedinstven (id = posetilac koga menjamo, njega ne racunamo)
    public bool PostojiBrojKarte(string brojKarte, int id)
    {
        return _posetilacDAO.NadjiSvePosetioce().Any(p => p.BrojClanskeKarte == brojKarte && p.Id != id);
    }

    public void Subscribe(IObserver observer)
    {
        _posetilacDAO.PosetilacSubject.Subscribe(observer);
    }


}