using System.ComponentModel;
using System.Text.RegularExpressions;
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
    private int brojStrana;
    public int BrojStrana
    {
        get { return brojStrana; }
        set
        {
            if (value != brojStrana)
            {
                brojStrana = value;
                OnPropertyChanged("BrojStrana");
            }
        }
    }
       public string Error => "";

    public string this[string columnName]
    {
        get
        {
            if (columnName == "Isbn")
            {
                if (!Regex.IsMatch(Isbn, @"^[0-9-]{10,17}$"))
                    return "ISBN sadrži 10 do 17 cifara i crtica";
            }
            else if (columnName == "Naziv")
            {
                if (string.IsNullOrWhiteSpace(Naziv))
                    return "Naziv je obavezan";
            }
            else if (columnName == "Cena")
            {
                if (Cena <= 0)
                    return "Cena mora biti veća od nule";
            }
            else if (columnName == "GodinaIzdavanja")
            {
                if (GodinaIzdavanja < 1000 || GodinaIzdavanja > DateTime.Now.Year)
                    return "Godina izdanja nije ispravna";
            }
            else if (columnName == "Zanr")
            {
                if (string.IsNullOrWhiteSpace(Zanr))
                    return "Žanr je obavezan";
            }
            else if (columnName == "BrojStrana")
            {
                if (BrojStrana <= 0)
                    return "Broj strana mora biti veći od nule";
            }
            return "";
        }
    }

    private readonly string[] _validatedProperties =
        { "Isbn", "Naziv", "Cena", "GodinaIzdavanja", "Zanr", "BrojStrana" };

    public bool IsValid
    {
        get
        {
            foreach (var property in _validatedProperties)
            {
                if (this[property] != "")
                    return false;
            }
            return true;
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
        BrojStrana = knjiga.BrojStrana;
    }
     public Knjiga toKnjiga()
    {
        Knjiga knjiga = new Knjiga();
        knjiga.Id = Id;
        knjiga.Isbn = Isbn;
        knjiga.Naziv = Naziv;
        knjiga.Cena = Cena;
        knjiga.GodinaIzdavanja = GodinaIzdavanja;
        knjiga.Zanr = Zanr;
        knjiga.BrojStrana = BrojStrana;
        return knjiga;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(string name)
    {
        if (PropertyChanged != null)
        {
            PropertyChanged(this, new PropertyChangedEventArgs(name));
            PropertyChanged(this, new PropertyChangedEventArgs("IsValid"));
        }
    }
}