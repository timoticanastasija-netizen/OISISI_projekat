OISISI projekat - desktop aplikacija za referenta sajma knjiga

| Uloga | Ime i prezime | Broj indeksa |
|---|---|---|
| Student 1 | Lidija Vidic | RA213/2025 |
| Student 2 | Anastasija Timotic | RA194/2023 |

## Struktura projekta

    SajamKnjiga.Core - modeli, serijalizacija, cuvanje u fajlove, DAO klase i Observer

    SajamKnjiga.CLI - konzolna aplikacija (meniji za sve entitete)

    SajamKnjiga.GUI - WPF aplikacija (glavni prozor, kontroleri, DTO klase i dijalozi)

    Data - tekstualni fajlovi sa podacima, pravi se automatski pri prvom pokretanju

## Pokretanje

Otvoriti `SajamKnjiga/SajamKnjiga.slnx` u Visual Studiju. Za grafičku aplikaciju
postaviti `SajamKnjiga.GUI` kao startup projekat (desni klik → Set as Startup Project),
a za konzolnu `SajamKnjiga.CLI`.

## Podela posla

### Kontrolna tačka 1 (model, serijalizacija, konzola)

#### Lidija Vidic (Student 1)
- Kreiranje solution-a (Core i CLI projekti)
- Serijalizacija i čuvanje u fajlove: `ISerializable`, `Serializer`, `Storage`, `Putanje`, `CsvFormat`
- Posetilac: `Posetilac`, `StatusPosetioca`, `PosetilacDAO`, `PosetilacConsoleView`
- Kupovina: `Kupovina`, `KupovinaDAO`, `KupovinaConsoleView`, prosečna ocena posetioca
- Izdavač: `Izdavac`, `IzdavacDAO`, `IzdavacConsoleView` (provera šefa izdavača)
- Lista želja: `StavkaListeZelja`, `ListaZeljaDAO`
- Učitavanje i povezivanje izdavača i lista želja u `Program.cs`

#### Anastasija Timotic (Student 2)
- Adresa, autor i knjiga: `Adresa`, `Autor`, `Knjiga`, `AutorKnjiga`
- `AutorDAO`, `KnjigaDAO` (veza autor–knjiga, kupci knjige)
- `ConsoleViewUtils` (unos podataka u konzoli)
- `AutorConsoleView`, `KnjigaConsoleView`
- Glavni meni i učitavanje podataka u `Program.cs`
- Referencijalni integritet pri brisanju autora i knjige

### Kontrolna tačka 2 (grafički interfejs, WPF)

#### Lidija Vidic (Student 1)
- Meni (`File`, `Edit`, `Help`) sa ikonicama i prečicama na tastaturi, prozor `About` (#menu_bar)
- Status bar: naziv aplikacije, naziv otvorenog taba, datum i vreme (#status_bar)
- Observer u `PosetilacDAO`
- `PosetilacDTO` sa validacijom, `PosetilacController`
- Prikaz posetilaca u tabeli (#prikaz_posetilaca)
- Dijalog za dodavanje posetioca `DodajPosetioca`, sa proverom jedinstvenog broja članske karte (#dodavanje_posetioca)
- Dijalog za izmenu posetioca `IzmeniPosetioca`, sa tabovima Informacije, Kupljene i Želje (#izmena_posetioca)
- Brisanje posetioca uz potvrdu, zajedno sa njegovim kupovinama i listom želja (#brisanje_posetioca)

#### Anastasija Timotic (Student 2)
- WPF projekat `SajamKnjiga.GUI`, glavni prozor (3/4 ekrana, centriran) sa tabovima (#glavni_prozor)
- Toolbar sa ikonicama i tooltip-ovima (#toolbar)
- Observer (`Subject`, `IObserver`) i obaveštavanje u `AutorDAO` i `KnjigaDAO`
- `Kontroleri` (pravljenje i povezivanje DAO objekata)
- `AutorDTO`, `AutorController`, prikaz, dodavanje, izmena i brisanje autora (#prikaz_autora, #dodavanje_autora, #izmena_autora, #brisanje_autora)
- `KnjigaDTO`, `KnjigaController`, prikaz i brisanje knjiga (#prikaz_knjiga, #brisanje_knjige)
- Dijalozi za dodavanje i izmenu knjige `DodajKnjigu`, `IzmeniKnjigu` (#dodavanje_knjige, #izmena_knjige; po specifikaciji stavke prvog studenta, uradila Anastasija)