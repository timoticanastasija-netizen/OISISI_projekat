using System.ComponentModel;
using SajamKnjiga.Core.Model;
using System.Text.RegularExpressions;

namespace SajamKnjiga.GUI.DTO;

// po uzoru na AutorDTO (vezbe 5 i 8)
public class PosetilacDTO : INotifyPropertyChanged, IDataErrorInfo
{
    public int Id { get; set; }
    private string ime = "";
    public string Ime
    {
        get { return ime; }
        set
        {
            if (value != ime)
            {
                ime = value;
                OnPropertyChanged("Ime");
            }
        }
    }
    private string prezime = "";
    public string Prezime
    {
        get { return prezime; }
        set
        {
            if (value != prezime)
            {
                prezime = value;
                OnPropertyChanged("Prezime");
            }
        }
    }
    private DateTime datumRodjenja = DateTime.Now;
    public DateTime DatumRodjenja
    {
        get { return datumRodjenja; }
        set
        {
            if (value != datumRodjenja)
            {
                datumRodjenja = value;
                OnPropertyChanged("DatumRodjenja");
            }
        }
    }
    private string ulica = "";
    public string Ulica
    {
        get { return ulica; }
        set
        {
            if (value != ulica)
            {
                ulica = value;
                OnPropertyChanged("Ulica");
            }
        }
    }
    private string broj = "";
    public string Broj
    {
        get { return broj; }
        set
        {
            if (value != broj)
            {
                broj = value;
                OnPropertyChanged("Broj");
            }
        }
    }
    private string grad = "";
    public string Grad
    {
        get { return grad; }
        set
        {
            if (value != grad)
            {
                grad = value;
                OnPropertyChanged("Grad");
            }
        }
    }
    private string drzava = "";
    public string Drzava
    {
        get { return drzava; }
        set
        {
            if (value != drzava)
            {
                drzava = value;
                OnPropertyChanged("Drzava");
            }
        }
    }
    private string telefon = "";
    public string Telefon
    {
        get { return telefon; }
        set
        {
            if (value != telefon)
            {
                telefon = value;
                OnPropertyChanged("Telefon");
            }
        }
    }
    private string email = "";
    public string Email
    {
        get { return email; }
        set
        {
            if (value != email)
            {
                email = value;
                OnPropertyChanged("Email");
            }
        }
    }
    private string brojClanskeKarte = "";
    public string BrojClanskeKarte
    {
        get { return brojClanskeKarte; }
        set
        {
            if (value != brojClanskeKarte)
            {
                brojClanskeKarte = value;
                OnPropertyChanged("BrojClanskeKarte");
            }
        }
    }
    private int trenutnaGodinaClanstva = 1;
    public int TrenutnaGodinaClanstva
    {
        get { return trenutnaGodinaClanstva; }
        set
        {
            if (value != trenutnaGodinaClanstva)
            {
                trenutnaGodinaClanstva = value;
                OnPropertyChanged("TrenutnaGodinaClanstva");
            }
        }
    }
    private StatusPosetioca status = StatusPosetioca.R;
    public StatusPosetioca Status
    {
        get { return status; }
        set
        {
            if (value != status)
            {
                status = value;
                OnPropertyChanged("Status");
            }
        }
    }

    // samo za prikaz u tabeli
    public string AdresaTekst
    {
        get { return Ulica + " " + Broj + ", " + Grad + ", " + Drzava; }
    }
    public string StatusTekst
    {
        get { return Status == StatusPosetioca.V ? "VIP" : "Redovan"; }
    }

    public PosetilacDTO()
    {

    }
    public PosetilacDTO(Posetilac posetilac)
    {
        Id = posetilac.Id;
        Ime = posetilac.Ime;
        Prezime = posetilac.Prezime;
        DatumRodjenja = posetilac.DatumRodjenja;
        Ulica = posetilac.Adresa.Ulica;
        Broj = posetilac.Adresa.Broj;
        Grad = posetilac.Adresa.Grad;
        Drzava = posetilac.Adresa.Drzava;
        Telefon = posetilac.Telefon;
        Email = posetilac.Email;
        BrojClanskeKarte = posetilac.BrojClanskeKarte;
        TrenutnaGodinaClanstva = posetilac.TrenutnaGodinaClanstva;
        Status = posetilac.Status;
    }
    public Posetilac toPosetilac()
    {
        Posetilac posetilac = new Posetilac();
        posetilac.Id = Id;
        posetilac.Ime = Ime;
        posetilac.Prezime = Prezime;
        posetilac.DatumRodjenja = DatumRodjenja;
        posetilac.Adresa = new Adresa(Ulica, Broj, Grad, Drzava);
        posetilac.Telefon = Telefon;
        posetilac.Email = Email;
        posetilac.BrojClanskeKarte = BrojClanskeKarte;
        posetilac.TrenutnaGodinaClanstva = TrenutnaGodinaClanstva;
        posetilac.Status = Status;

        return posetilac;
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
            else if (columnName == "DatumRodjenja")
            {
                if (DatumRodjenja.Date >= DateTime.Today)
                    return "Datum rođenja mora biti u prošlosti";
            }
            else if (columnName == "Telefon")
            {
                if (!Regex.IsMatch(Telefon, @"^\+?[0-9 /-]{6,15}$"))
                    return "Telefon nije u ispravnom formatu";
            }
            else if (columnName == "Email")
            {
                if (!Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    return "Email nije u ispravnom formatu";
            }
            else if (columnName == "BrojClanskeKarte")
            {
                if (!Regex.IsMatch(BrojClanskeKarte, @"^SK-\d+-\d{4}$"))
                    return "Broj članske karte mora biti oblika SK-1-2023";
            }
            else if (columnName == "TrenutnaGodinaClanstva")
            {
                if (TrenutnaGodinaClanstva < 0)
                    return "Godina članstva ne može biti negativna";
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
        { "Ime", "Prezime", "DatumRodjenja", "Telefon", "Email", "BrojClanskeKarte",
          "TrenutnaGodinaClanstva", "Ulica", "Broj", "Grad", "Drzava" };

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