OISISI projekat - desktop aplikacija za referenta sajma knjiga

| Uloga | Ime i prezime | Broj indeksa |
|---|---|---|
| Student 1 | Lidija Vidic | RA213/2025 |
| Student 2 | Anastasija Timotic | RA194/2023 |

## Struktura projekta

| Projekat | Sadržaj |
|---|---|
| `SajamKnjiga.Core` | modeli, serijalizacija, čuvanje u fajlove, DAO klase, Observer |
| `SajamKnjiga.CLI` | konzolna aplikacija (meniji za sve entitete) |
| `SajamKnjiga.GUI` | WPF aplikacija (prozori, kontroleri, DTO klase, dijalozi) |
| `Data` | tekstualni fajlovi sa podacima (pravi se automatski pri prvom pokretanju) |


## Podela posla

### Kontrolna tačka 1 – model, serijalizacija, konzola

#### Lidija Vidic (Student 1)
- Kreiranje solution-a sa Core i CLI projektima
- Serijalizacija: `ISerializable`, `Serializer`, `Storage`, `Putanje`, `CsvFormat`
- Posetilac: model, `PosetilacDAO`, konzolni meni
- Kupovina: model, `KupovinaDAO`, konzolni meni, prosečna ocena posetioca
- Izdavač: model, `IzdavacDAO`, konzolni meni, provera šefa izdavača
- Lista želja: `StavkaListeZelja`, `ListaZeljaDAO`

#### Anastasija Timotic (Student 2)
- Adresa: model
- Autor: model, `AutorDAO`, konzolni meni
- Knjiga: model, `KnjigaDAO`, konzolni meni, veza autor–knjiga (`AutorKnjiga`)
- Glavni meni konzole, učitavanje podataka, `ConsoleViewUtils`
- Referencijalni integritet pri brisanju autora i knjige

### Kontrolna tačka 2 – grafički interfejs (WPF)

#### Lidija Vidic (Student 1)
- Meni `File` / `Edit` / `Help` sa ikonicama i prečicama, prozor `About` (#menu_bar)
- Status bar sa nazivom aplikacije i taba, datumom i vremenom (#status_bar)
- Posetioci: prikaz, dodavanje, izmena (tabovi Informacije, Kupljene, Želje) i brisanje
  (#prikaz_posetilaca, #dodavanje_posetioca, #izmena_posetioca, #brisanje_posetioca)
- Knjige: dodavanje i izmena (#dodavanje_knjige, #izmena_knjige)
- `PosetilacDTO`, `PosetilacController`, Observer u `PosetilacDAO`

#### Anastasija Timotic (Student 2)
- WPF projekat, glavni prozor 3/4 ekrana sa tabovima (#glavni_prozor)
- Toolbar sa ikonicama i tooltip-ovima (#toolbar)
- Autori: prikaz, dodavanje, izmena i brisanje
  (#prikaz_autora, #dodavanje_autora, #izmena_autora, #brisanje_autora)
- Knjige: prikaz i brisanje (#prikaz_knjiga, #brisanje_knjige)
- `AutorDTO`, `KnjigaDTO`, `AutorController`, `KnjigaController`, `Kontroleri`,
  Observer (`Subject`, `IObserver`)