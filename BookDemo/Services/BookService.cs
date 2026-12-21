using System.Text.Json;
using BookDemo.Models;

namespace BookDemo.Services;

public class BookService
{
    private const string FileName = "books.json";

    private readonly JsonSerializerOptions jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
 
    };

    private string DataFilePath =>
        Path.Combine(FileSystem.AppDataDirectory, FileName);


    public async Task<List<Book>> LoadBooksAsync()
    {

        if (!File.Exists(DataFilePath))
        {
            List<Book> initialBooks = await LoadInitialBooksAsync();
            await SaveBooksAsync(initialBooks);
            return initialBooks;
        }
        string json = await File.ReadAllTextAsync(DataFilePath);

        return JsonSerializer.Deserialize<List<Book>>(
            json,
            jsonOptions) ?? new List<Book>();
        }

        public async Task SaveBooksAsync(IEnumerable<Book> books)
        {
            string json = JsonSerializer.Serialize(books, jsonOptions);
            await File.WriteAllTextAsync(DataFilePath, json);
        }

        private async Task<List<Book>> LoadInitialBooksAsync()
        {

            using Stream stream = await FileSystem.Current.OpenAppPackageFileAsync(FileName);


            using StreamReader reader = new(stream);
            string json = await reader.ReadToEndAsync();

            return JsonSerializer.Deserialize<List<Book>>(
            json,
            jsonOptions) ?? new List<Book>();
    }
}

/*
================================================================================
YLÄTASON KUVAUS
================================================================================
Tiedosto: Services/BookService.cs
Tarkoitus: Huolehtii kirjadatan lukemisesta ja tallentamisesta JSON-tiedostoon.
Eristää tiedostojärjestelmän käsittelyn muusta sovelluksesta, jotta
ViewModel-luokkien ei tarvitse tietää, missä tai miten data säilytetään.

================================================================================
PSEUDOKOODI
================================================================================
LUOKKA BookService:
  VAKIO FileName = "books.json"
  DataFilePath = sovelluksen datakansio + "/" + FileName

  FUNKTIO LoadBooksAsync():
    JOS DataFilePath ei ole olemassa:
      alkuKirjat = lue paketin mukana tullut books.json (LoadInitialBooksAsync)
      tallenna alkuKirjat -> DataFilePath (SaveBooksAsync)
      PALAUTA alkuKirjat
    lue teksti tiedostosta DataFilePath
    muunna JSON -> List<Book> (tai tyhjä lista jos null)
    PALAUTA kirjalista

  FUNKTIO SaveBooksAsync(books):
    muunna books -> sisennetty JSON-teksti
    kirjoita JSON tiedostoon DataFilePath

  FUNKTIO LoadInitialBooksAsync():
    avaa sovelluspaketin sisäinen books.json (Resources/Raw) virtana
    lue koko virran sisältö tekstinä
    muunna JSON -> List<Book> (tai tyhjä lista jos null)
    PALAUTA kirjalista

================================================================================
TARKEMPI KUVAUS
================================================================================
- FileName & DataFilePath: Yhdistää FileSystem.AppDataDirectory-polun ja
  tiedostonimen. AppDataDirectory on laitekohtainen kansio, johon sovelluksella
  on luku- ja kirjoitusoikeudet.

- jsonOptions:
    - PropertyNameCaseInsensitive = true: Hyväksyy JSON-avaimet kirjainkoosta
      riippumatta (esim. "title" vs. "Title").
    - WriteIndented = true: Muotoilee tallennettavan JSON-tiedoston siististi
      sisennetyksi, jotta sitä on helppo lukea käsin.

- LoadBooksAsync(): Ensimmäisellä käynnistyskerralla paikallista tiedostoa ei
  vielä ole, joten se alustetaan kopioimalla sovelluspaketin oletuskirjat.
  Seuraavilla kerroilla data luetaan suoraan muokattavasta datakansiosta.

- SaveBooksAsync(IEnumerable<Book>): Serialisoi annetun kirjakokoelman ja
  ylikirjoittaa DataFilePath-tiedoston.

- LoadInitialBooksAsync(): Lukee sovelluksen mukana toimitettavan
  oletustiedoston OpenAppPackageFileAsync-metodilla. Käyttää using-lauseita,
  jotta Stream ja StreamReader vapautetaan heti lukemisen jälkeen.
*/