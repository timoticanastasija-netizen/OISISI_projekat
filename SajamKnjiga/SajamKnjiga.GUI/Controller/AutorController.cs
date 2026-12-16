using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Model;
using SajamKnjiga.Core.Observer;

namespace SajamKnjiga.GUI.Controller;

public class AutorController
{
    private readonly  AutorDAO _autorDAO;
    public AutorController(AutorDAO autorDAO)
    {
        _autorDAO = autorDAO;
    }
    public List<Autor> GetAllAutori()
    {
        return _autorDAO.NadjiSveAutore();
    }

    public void AddAutor(Autor autor)
    {
        _autorDAO.DodajAutora(autor);
    }
    public void UpdateAutor(Autor autor)
    {
        _autorDAO.IzmeniAutora(autor);
    }
    public void DeleteAutor(int autorId)
    {
        _autorDAO.ObrisiAutora(autorId);
    }
    public void Subscribe(IObserver observer)
    {
        _autorDAO.AutorSubject.Subscribe(observer);
    }
}