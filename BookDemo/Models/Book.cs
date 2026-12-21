namespace BookDemo.Models;

public class Book
{
    public int Id {  get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}


/*============================================================================
  YLÄTASON KUVAUS
  ============================================================================
  Tiedosto: Models/Book.cs
  Tarkoitus: Malliluokka (Model), joka kuvaa yksittäisen kirjan perustiedot.
  Luokkaa käytetään tiedon siirtämiseen ja näyttämiseen sovelluksen eri
  kerrosten (Data, ViewModel, View) välillä.
  
  ============================================================================
  PSEUDOKOODI
  ============================================================================
  LUOKKA Book:
    Id          <- kokonaisluku (kirjan yksilöllinen tunniste)
    Title       <- merkkijono, oletuksena tyhjä ""
    Author      <- merkkijono, oletuksena tyhjä ""
    Description <- merkkijono, oletuksena tyhjä ""
    
  ============================================================================
  TARKEMPI KUVAUS
  ============================================================================
  - Id (int): Yksilöi jokaisen kirjan. Mahdollistaa myöhemmin esim. kirjan
    muokkauksen, poiston tai hakemisen tietokannasta.

  - Title (string): Kirjan nimi. Alustetaan arvoon string.Empty null-virheiden
    ja C#:n käännösvaroitusten välttämiseksi.

  - Author (string): Kirjan tekijä. Alustetaan arvoon string.Empty.

  - Description (string): Lyhyt kuvaus kirjasta. Alustetaan arvoon
    string.Empty.
  
  Arkkitehtuuri: Puhdas dataloukko (POCO), ei sisällä sovelluslogiikkaa tai
  riippuvuuksia käyttöliittymään (XAML).
  ============================================================================
 */