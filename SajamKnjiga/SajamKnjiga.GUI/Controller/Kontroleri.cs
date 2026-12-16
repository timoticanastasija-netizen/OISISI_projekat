using SajamKnjiga.Core.DAO;

namespace SajamKnjiga.GUI.Controller;

public class Kontroleri
{
    public AutorController AutorController { get; set; }
    public KnjigaController KnjigaController { get; set; }
    public PosetilacController PosetilacController { get; set; }

    public Kontroleri()
    {
        KupovinaDAO kupovinaDAO = new KupovinaDAO();
        ListaZeljaDAO listaZeljaDAO = new ListaZeljaDAO();
        KnjigaDAO knjigaDAO = new KnjigaDAO(kupovinaDAO, listaZeljaDAO);
        IzdavacDAO izdavacDAO = new IzdavacDAO();
        AutorDAO autorDAO = new AutorDAO(knjigaDAO, izdavacDAO);
        PosetilacDAO posetilacDAO = new PosetilacDAO();

        knjigaDAO.Povezi(autorDAO.NadjiSveAutore());
        kupovinaDAO.PoveziKupovineSaPosetiocima(posetilacDAO.NadjiSvePosetioce(), knjigaDAO.SveKnjige());
        knjigaDAO.PoveziKupce(kupovinaDAO.NadjiSveKupovine());
        izdavacDAO.Povezi(autorDAO.NadjiSveAutore(), knjigaDAO.SveKnjige());
        listaZeljaDAO.Povezi(posetilacDAO.NadjiSvePosetioce(), knjigaDAO.SveKnjige());

        AutorController = new AutorController(autorDAO);
        KnjigaController = new KnjigaController(knjigaDAO);
        PosetilacController = new PosetilacController(posetilacDAO, kupovinaDAO, listaZeljaDAO);
    }
}