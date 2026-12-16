using System.ComponentModel;
using SajamKnjiga.Core.Model;

namespace SajamKnjiga.GUI.DTO;

public class KnjigaDTO : INotifyPropertyChanged
{
    public int Id { get; set; }

    private string isbn = "";
    public string Isbn
    {
        get { return isbn; }
        set
        {
            if (value != isbn)
            {
                isbn = value;
                OnPropertyChanged("Isbn");
            }
        }
    }

    private string naziv = "";
    public string Naziv
    {
        get { return naziv; }
        set
        {
            if (value != naziv)
            {
                naziv = value;
                OnPropertyChanged("Naziv");
            }
        }
    }

    private decimal cena;
    public decimal Cena
    {
        get { return cena; }
        set
        {
            if (value != cena)
            {
                cena = value;
                OnPropertyChanged("Cena");
            }
        }
    }

    private int godinaIzdavanja;
    public int GodinaIzdavanja
    {
        get { return godinaIzdavanja; }
        set
        {
            if (value != godinaIzdavanja)
            {
                godinaIzdavanja = value;
                OnPropertyChanged("GodinaIzdavanja");
            }
        }
    }

    private string zanr = "";
    public string Zanr
    {
        get { return zanr; }
        set
        {
            if (value != zanr)
            {
                zanr = value;
                OnPropertyChanged("Zanr");
            }
        }
    }

    public KnjigaDTO()
    {
    }

    public KnjigaDTO(Knjiga knjiga)
    {
        Id = knjiga.Id;
        Isbn = knjiga.Isbn;
        Naziv = knjiga.Naziv;
        Cena = knjiga.Cena;
        GodinaIzdavanja = knjiga.GodinaIzdavanja;
        Zanr = knjiga.Zanr;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(string name)
    {
        if (PropertyChanged != null)
        {
            PropertyChanged(this, new PropertyChangedEventArgs(name));
        }
    }
}