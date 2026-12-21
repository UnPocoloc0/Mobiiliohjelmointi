using System.Collections.ObjectModel;
using BookDemo.Models;

namespace BookDemo.Services;

public class BookRepository
{
    private readonly BookService bookService;

    public ObservableCollection<Book> Books { get; } = new();

    public bool IsLoaded { get; set; } 

    public BookRepository(BookService bookService)
    {
        this.bookService = bookService;
    }

    public async Task LoadAsync()
    {
        if (IsLoaded)
            return;

        List<Book> books = await bookService.LoadBooksAsync();

        Books.Clear();

        foreach (Book book in books)
            Books.Add(book);

        IsLoaded = true;
    }


    public async Task AddAsync(Book book)

    {
        Books.Add(book);
        await SaveAsync();

    }

    public async Task RemoveAsync(Book book)
    {
        Books.Remove(book);
        await SaveAsync();
    }

    public int GetNextId()
    {

        return Books.Count == 0 ? 1 : Books.Max(book => book.Id) + 1;

    }
    private async Task SaveAsync()
    {
        await bookService.SaveBooksAsync(Books);
    }
}

/*
================================================================================
YLÄTASON KUVAUS
================================================================================
Tiedosto: Services/BookRepository.cs
Tarkoitus: Toimii sovelluksen yhteisenä tietovarastona (Repository) ja yhtenä
totuuden lähteenä (Single Source of Truth) kirjalistalle. Pitää kirjat
muistissa ObservableCollection-kokoelmassa ja koordinoi muutosten tallennuksen
BookService-luokan kautta JSON-tiedostoon.

================================================================================
PSEUDOKOODI
================================================================================
LUOKKA BookRepository:
  KENTÄT:
    bookService (yksityinen viite BookService-luokkaan)
    Books = uusi tyhjä ObservableCollection<Book>
    IsLoaded = epätosi (bool)

  KONSTRUKTORI(bookService):
    tallenna saatu bookService omaan kenttään

  FUNKTIO LoadAsync():
    JOS IsLoaded on tosi:
      lopeta (älä lataa uudestaan)
    books = kutsu bookService.LoadBooksAsync()
    tyhjennä Books
    käy läpi jokainen book listasta books:
      lisää book kokoelmaan Books
    aseta IsLoaded = tosi

  FUNKTIO AddAsync(book):
    lisää book kokoelmaan Books
    kutsu SaveAsync()

  FUNKTIO RemoveAsync(book):
    poista book kokoelmasta Books
    kutsu SaveAsync()

  FUNKTIO GetNextId():
    JOS Books on tyhjä:
      PALAUTA 1
    MUUTOIN:
      PALAUTA suurin nykyinen Id + 1

  FUNKTIO SaveAsync() (yksityinen):
    kutsu bookService.SaveBooksAsync(Books)

================================================================================
TARKEMPI KUVAUS
================================================================================
- bookService: Saa riippuvuuden konstruktorin kautta (Dependency Injection).
  Näin Repository ei luo itse tiedostopalvelua, vaan käyttää jaettua instanssia.

- Books (ObservableCollection<Book>): Kokoelma, joka ilmoittaa automaattisesti
  käyttöliittymälle (XAML), kun siihen lisätään tai siitä poistetaan kirjoja.

- IsLoaded (bool): Estää turhat uudelleenlataukset tiedostosta, kun data on jo
  luettu muistiin kertaalleen.

- LoadAsync(): Hakee kirjat BookServiceltä ja täyttää jaetun Books-kokoelman.

- AddAsync(Book) / RemoveAsync(Book): Päivittää ensin muistissa olevan listan
  ja kutsuu sen jälkeen SaveAsync()-metodia muutoksen tallentamiseksi levylle.

- GetNextId(): Laskee uudelle kirjalle seuraavan vapaan tunnisteen (1, jos
  lista on tyhjä, muutoin suurin olemassa oleva Id + 1).

- SaveAsync(): Yksityinen apumetodi, joka siirtää tallennusvastuun
  BookService-luokalle.
*/