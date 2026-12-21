using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BookDemo.Models;
using BookDemo.Services;

namespace BookDemo.ViewModels;


public partial class AddBookViewModel : ObservableObject
{
    private readonly BookRepository repository;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string title = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string author = string.Empty;


    [ObservableProperty]
    private string description = string.Empty;

    [ObservableProperty]
    private string validationMessage = string.Empty;


    public AddBookViewModel(BookRepository repository)
    {
        this.repository = repository;
    }

    private bool CanSave()
    {
        return !string.IsNullOrWhiteSpace(Title) 
            && !string.IsNullOrWhiteSpace(Author);
    }

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync()
    {

        Book newBook = new()
        {
            Id = repository.GetNextId(),
            Title = Title.Trim(),
            Author = Author.Trim(),
            Description = Description.Trim()
        };
        try
        {
            await repository.AddAsync(newBook);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {

            ValidationMessage =
                $"Tallentaminen epäonnistui: {ex.Message}";
        }
    }


    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

}


/*
================================================================================
YLÄTASON KUVAUS
================================================================================
Tiedosto: ViewModels/AddBookViewModel.cs
Tarkoitus: Vastaa uuden kirjan lisäämissivun logiikasta, lomakkeen kenttien
tilanhallinnasta, validoinnista (Tallennus sallittu vain jos nimi ja tekijä on
annettu) sekä kirjan tallentamisesta yhteisen BookRepository-tietovaraston
kautta.

================================================================================
PSEUDOKOODI
================================================================================
LUOKKA AddBookViewModel (perii ObservableObject):
  KENTÄT:
    repository (yksityinen viite BookRepository-luokkaan)
    title = "" (ilmoittaa muutoksesta SaveCommandille)
    author = "" (ilmoittaa muutoksesta SaveCommandille)
    description = ""
    validationMessage = ""

  KONSTRUKTORI(repository):
    tallenna saatu repository omaan kenttään

  FUNKTIO CanSave():
    PALAUTA (Title ei ole tyhjä/välilyöntejä) JA
            (Author ei ole tyhjä/välilyöntejä)

  KOMENTO SaveAsync() [ehto: CanSave]:
    luo uusi Book-olio:
      Id = repository.GetNextId()
      Title = Title ilman alku-/loppuvälilyöntejä
      Author = Author ilman alku-/loppuvälilyöntejä
      Description = Description ilman alku-/loppuvälilyöntejä
    YRITÄ:
      kutsu repository.AddAsync(newBook)
      palaa edelliselle sivulle ("..")
    JOS VIRHE (ex):
      aseta ValidationMessage = "Tallentaminen epäonnistui: " + ex.Message

  KOMENTO CancelAsync():
    palaa edelliselle sivulle ("..")

================================================================================
TARKEMPI KUVAUS
================================================================================
- [ObservableProperty] (title, author, description, validationMessage):
  CommunityToolkit.Mvvm generoi taustalla julkiset ominaisuudet (isolla
  alkukirjaimella) ja lähettää muutosilmoitukset XAML-käyttöliittymälle.

- [NotifyCanExecuteChangedFor(nameof(SaveCommand))]: Aina kun Title tai Author
  muuttuu, käyttöliittymää pyydetään tarkistamaan uudelleen SaveCommandin
  CanSave()-ehto, jolloin Tallenna-painike aktivoituu/deaktivoituu heti.

- repository: Saa jaetun BookRepository-instanssin konstruktorin kautta
  (Dependency Injection).

- CanSave(): Estää tyhjän kirjan tallentamisen tarkistamalla, että sekä Title
  että Author sisältävät muutakin kuin välilyöntejä.

- SaveAsync() -> [RelayCommand(CanExecute = nameof(CanSave))]: Generoi
  SaveCommand-komennon. Trim()-metodi siistii ylimääräiset välilyönnit ennen
  tallennusta. Virhetilanteessa poikkeus napataan ja näytetään
  ValidationMessage-tekstinä.

- CancelAsync() -> [RelayCommand]: Generoi CancelCommand-komennon, joka
  navigoi suoraan takaisin edelliselle sivulle Shell-reitityksellä ("..").
*/