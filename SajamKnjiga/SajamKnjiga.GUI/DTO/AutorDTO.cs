using System.ComponentModel;
using System.Drawing;
using SajamKnjiga.Core.Model;
using System.Text.RegularExpressions;

namespace SajamKnjiga.GUI.DTO;

public class 
AutorDTO : INotifyPropertyChanged, IDataErrorInfo
{
    public int  Id { get; set; }
    private string ime = "";
    public string Ime
    {
        get{return ime;}
        set
        {
            if(value!= ime)
            {
                ime = value;
                OnPropertyChanged("Ime");
            }
        }
    }
    private string prezime = "";
    public string Prezime
    {
        get{return prezime;}
        set
        {
            if(value!= prezime)
            {
                prezime = value;
                OnPropertyChanged("Prezime");
            }
        }
    }
    private string brojLicneKarte = "";
    public string BrojLicneKarte
    {
        get{return brojLicneKarte;}
        set
        {
            if(value!= brojLicneKarte)
            {
                brojLicneKarte = value;
                OnPropertyChanged("BrojLicneKarte");
            }
        }
    }
    private DateTime datumRodjenja = DateTime.Now;
    public DateTime DatumRodjenja
    {
        get{return datumRodjenja;}
        set
        {
            if(value!= datumRodjenja)
            {
                datumRodjenja = value;
                OnPropertyChanged("DatumRodjenja");
            }
        }
    }
    private string email = "";
    public string Email
    {
        get{return email;}
        set
        {
            if(value!= email)
            {
                email = value;
                OnPropertyChanged("Email");
            }
        }
    }
    private string telefon = "";
    public string Telefon
    {
        get{return telefon;}
        set
        {
            if(value!= telefon)
            {
                telefon= value;
                OnPropertyChanged("Telefon");
            }
        }
    }
    private int godineIskustva;
    public int GodineIskustva
    {
        get{return godineIskustva;}
        set
        {
            if(value!= godineIskustva)
            {
                godineIskustva=value;
                OnPropertyChanged("GodineIskustva");
            }
        }
    }
    private string ulica="";
    public string Ulica
    {
        get{return ulica;}
        set
        {
            if(value!= ulica)
            {
                ulica=value;
                OnPropertyChanged("Ulica");
            }
        }
    }
    private string broj="";
    public string Broj
    {
        get{return broj;}
        set
        {
            if(value!= broj)
            {
                broj=value;
                OnPropertyChanged("Broj");
            }
        }
    }
    private string grad="";
    public string Grad
    {
        get{return grad;}
        set
        {
            if(value!= grad)
            {
                grad=value;
                OnPropertyChanged("Grad");
            }
        }
    }
    private string drzava="";
    public string Drzava
    {
        get{return drzava;}
        set
        {
            if(value!= drzava)
            {
                drzava=value;
                OnPropertyChanged("Drzava");
            }
        }
    }

    public AutorDTO()
    {
        
    }
    public AutorDTO(Autor autor)
    {
        Id = autor.Id;
        Ime = autor.Ime;
        Prezime = autor.Prezime;
        BrojLicneKarte = autor.BrojLicneKarte;
        DatumRodjenja = autor.DatumRodjenja;
        Email = autor.Email;
        Telefon = autor.Telefon;
        GodineIskustva = autor.GodineIskustva;
        Ulica = autor.Adresa.Ulica;
        Broj = autor.Adresa.Broj;
        Grad = autor.Adresa.Grad;
        Drzava = autor.Adresa.Drzava;
    }
    public Autor toAutor()
    {
        Autor autor = new Autor();
        autor.Id = Id;
        autor.Ime = Ime;
        autor.Prezime = Prezime;
        autor.BrojLicneKarte = BrojLicneKarte;
        autor.DatumRodjenja = DatumRodjenja;
        autor.Email = Email;
        autor.Telefon = Telefon;
        autor.GodineIskustva = GodineIskustva;
        autor.Adresa = new Adresa(Ulica, Broj, Grad, Drzava);

        return autor;
    }
    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(string name)
    {
        if(PropertyChanged != null)
        {
            PropertyChanged(this, new PropertyChangedEventArgs(name));
            PropertyChanged(this, new PropertyChangedEventArgs("IsValid"));
        }
    }
    public string Error => "";

public string this[string columnName]
{
    get
    {
        if (columnName == "Ime")
        {
            if (string.IsNullOrWhiteSpace(Ime))
                return "Ime je obavezno";
            if (!Regex.IsMatch(Ime, @"^\p{L}+([ -]\p{L}+)*$"))
                return "Ime sme da sadrži samo slova";
        }
        else if (columnName == "Prezime")
        {
            if (string.IsNullOrWhiteSpace(Prezime))
                return "Prezime je obavezno";
            if (!Regex.IsMatch(Prezime, @"^\p{L}+([ -]\p{L}+)*$"))
                return "Prezime sme da sadrži samo slova";
        }
        else if (columnName == "BrojLicneKarte")
        {
            if (!Regex.IsMatch(BrojLicneKarte, @"^\d{9}$"))
                return "Broj lične karte ima tačno 9 cifara";
        }
        else if (columnName == "DatumRodjenja")
        {
            if (DatumRodjenja.Date >= DateTime.Today)
                return "Datum rođenja mora biti u prošlosti";
        }
        else if (columnName == "Email")
        {
            if (!Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return "Email nije u ispravnom formatu";
        }
        else if (columnName == "Telefon")
        {
            if (!Regex.IsMatch(Telefon, @"^\+?[0-9 /-]{6,15}$"))
                return "Telefon nije u ispravnom formatu";
        }
        else if (columnName == "GodineIskustva")
        {
            if (GodineIskustva < 0)
                return "Godine iskustva ne mogu biti negativne";
        }
        else if (columnName == "Ulica" || columnName == "Broj" || columnName == "Grad" || columnName == "Drzava")
        {
            string vrednost = columnName == "Ulica" ? Ulica
                            : columnName == "Broj" ? Broj
                            : columnName == "Grad" ? Grad
                            : Drzava;
            if (string.IsNullOrWhiteSpace(vrednost))
                return "Polje je obavezno";
        }
        return "";
    }
}

private readonly string[] _validatedProperties =
    { "Ime", "Prezime", "BrojLicneKarte", "DatumRodjenja", "Email",
      "Telefon", "GodineIskustva", "Ulica", "Broj", "Grad", "Drzava" };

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

}

