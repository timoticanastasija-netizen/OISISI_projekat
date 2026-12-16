using System.ComponentModel;
using SajamKnjiga.Core.Model;

namespace SajamKnjiga.GUI.DTO;

public class 
AutorDTO : INotifyPropertyChanged
{
    public int  Id { get; set; }
    private string ime = " ";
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
    private string prezime = " ";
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
    private string brojLicneKarte = " ";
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
    private string email = " ";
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
        return autor;
    }
    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(string name)
    {
        if(PropertyChanged != null)
        {
            PropertyChanged(this, new PropertyChangedEventArgs(name));
        }
    }

}

