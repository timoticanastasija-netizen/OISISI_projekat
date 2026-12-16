using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Model;
using SajamKnjiga.Core.Observer;

namespace SajamKnjiga.GUI.Controller;

public class KnjigaController
{
    private readonly KnjigaDAO _knjigaDAO;

    public KnjigaController(KnjigaDAO knjigaDAO)
    {
        _knjigaDAO = knjigaDAO;
    }

    public List<Knjiga> GetAllKnjige()
    {
        return _knjigaDAO.SveKnjige();
    }
     public void AddKnjiga(Knjiga knjiga)
    {
        _knjigaDAO.DodajKnjigu(knjiga);
    }

    public void DeleteKnjiga(int knjigaId)
    {
        _knjigaDAO.ObrisiKnjigu(knjigaId);
    }

    public void Subscribe(IObserver observer)
    {
        _knjigaDAO.KnjigaSubject.Subscribe(observer);
    }
}