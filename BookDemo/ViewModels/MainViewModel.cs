using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BookDemo.Models;
using BookDemo.Services;
using BookDemo.Views;

namespace BookDemo.ViewModels;

public partial class MainViewModel : ObservableObject
{

    public ObservableCollection<Book> Books => repository.Books;
    private readonly BookRepository repository;
    public int BookCount => Books.Count;



    [ObservableProperty]
    private string pageTitle = "Kirjalista";

    [ObservableProperty]
    private string statusMessage = "Kirjoja ei ole vielä ladattu";

    [ObservableProperty]
    private bool isLoading;


    public MainViewModel(BookRepository repository)
    {
        this.repository = repository;

        Books.CollectionChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(BookCount));

            StatusMessage = $"Kirjalista päivitetty, Kirjoja yhteensä: {Books.Count}";
        };

    }

    [RelayCommand]
    private async Task LoadBooksAsync()
    {
        if (IsLoading)
            return;

        try
        {
            IsLoading = true;
            StatusMessage = "Ladataan kirjoja...";

            await repository.LoadAsync();
            StatusMessage = $"Kirjoja yhteensä: {Books.Count}";

        }
        catch (Exception ex)
        {

            StatusMessage = $"Kirjojen lataaminen epäonnistui: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
  
        }

    }


    [RelayCommand]
    private async Task GoToAddBookAsync()
    {
        await Shell.Current.GoToAsync(nameof(AddBookPage));
    }

    [RelayCommand]
    private async Task GoToAboutAsync()
    {
        await Shell.Current.GoToAsync(nameof(AboutPage));
    }

    [RelayCommand]
    private async Task DeleteBookAsync(Book book)
    {
        if (book is null)
            return;

        bool delete = await Shell.Current.DisplayAlertAsync(
            "poista kirja",
            $"poistetaanko {book.Title}?",
            "poista",
            "peruuta");

        if (!delete)
            return;

        try
        {
            await repository.RemoveAsync(book);

            StatusMessage = $"Kirja poistettu. Kirjoja yhteensä: {Books.Count}";
        }
        catch (Exception ex)
        {

            StatusMessage = $"Poistaminen epäonnistui: {ex.Message}";
        }
    }
}

/*
================================================================================
YLÄTASON KUVAUS
================================================================================
Tiedosto: ViewModels/MainViewModel.cs
Tarkoitus: Vastaa pääsivun (kirjalista) toimintalogiikasta ja tilanhallinnasta.
Lukee kirjat jaetun BookRepository-tietovaraston kautta, reagoi listan
muutoksiin automaattisesti, hoitaa kirjan poiston vahvistusdialogilla sekä
ohjaa navigointia lisäys- ja tietosivuille.

================================================================================
PSEUDOKOODI
================================================================================
LUOKKA MainViewModel (perii ObservableObject):
  KENTÄT & OMINAISUUDET:
    repository (yksityinen viite BookRepository-luokkaan)
    Books = viite repository.Books-kokoelmaan
    BookCount = Books.Count
    pageTitle = "Kirjalista"
    statusMessage = "Kirjoja ei ole vielä ladattu"
    isLoading = epätosi (bool)

  KONSTRUKTORI(repository):
    tallenna saatu repository omaan kenttään
    kuuntele Books.CollectionChanged-tapahtumaa:
      ilmoita käyttöliittymälle, että BookCount muuttui
      päivitä StatusMessage = "Kirjalista päivitetty, Kirjoja yhteensä: X"

  KOMENTO LoadBooksAsync():
    JOS IsLoading on tosi:
      lopeta (estetään päällekkäiset lataukset)
    YRITÄ:
      aseta IsLoading = tosi
      aseta StatusMessage = "Ladataan kirjoja..."
      kutsu repository.LoadAsync()
      aseta StatusMessage = "Kirjoja yhteensä: X"
    JOS VIRHE (ex):
      aseta StatusMessage = "Kirjojen lataaminen epäonnistui: " + ex.Message
    LOPUKSI:
      aseta IsLoading = epätosi

  KOMENTO GoToAddBookAsync():
    navigoi sivulle AddBookPage

  KOMENTO GoToAboutAsync():
    navigoi sivulle AboutPage

  KOMENTO DeleteBookAsync(book):
    JOS book on null:
      lopeta
    kysy käyttäjältä vahvistusdialogilla (poista / peruuta)
    JOS käyttäjä peruutti:
      lopeta
    YRITÄ:
      kutsu repository.RemoveAsync(book)
      aseta StatusMessage = "Kirja poistettu. Kirjoja yhteensä: X"
    JOS VIRHE (ex):
      aseta StatusMessage = "Poistaminen epäonnistui: " + ex.Message

================================================================================
TARKEMPI KUVAUS
================================================================================
- Books & BookCount: Books osoittaa suoraan BookRepositoryn jakamaan
  ObservableCollection-kokoelmaan. BookCount on laskettu ominaisuus, joka
  palauttaa listan nykyisen koon.

- Books.CollectionChanged: Kun kokoelmaan lisätään tai siitä poistetaan kirja
  missä tahansa päin sovellusta, tapahtumankäsittelijä päivittää sekä
  BookCount-sidonnan että StatusMessage-tekstin automaattisesti.

- [ObservableProperty] (pageTitle, statusMessage, isLoading):
  CommunityToolkit.Mvvm generoi julkiset ominaisuudet (isolla alkukirjaimella)
  ja lähettää muutosilmoitukset XAML-käyttöliittymälle.

- LoadBooksAsync() -> [RelayCommand]: Generoi LoadBooksCommand-komennon.
  Käyttää finally-lohkoa IsLoading = false asettamiseen (isolla I:llä, jotta
  käyttöliittymä saa tiedon latauksen päättymisestä myös virhetilanteessa).

- GoToAddBookAsync() / GoToAboutAsync() -> [RelayCommand]: Hoitavat siirtymän
  toisiin sivuihin Shell.Current.GoToAsync-reitityksellä.

- DeleteBookAsync(Book) -> [RelayCommand]: Generoi DeleteBookCommand-komennon.
  Varmistaa ensin Shell.Current.DisplayAlertAsync-dialogilla, että käyttäjä
  haluaa poistaa kirjan, ja poistaa sen vasta hyväksynnän jälkeen repositoryn
  kautta.
*/
