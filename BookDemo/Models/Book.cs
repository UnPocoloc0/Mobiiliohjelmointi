namespace BookDemo.Models;

public class Book
{
    public int Id {  get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

/*
 Luo oma profiili Visual Studion asetuksissa:

Mene Tools → Options → Environment → Terminal.

Paina Add, anna nimeksi esimerkiksi Git, ja valitse komentoriviksi PowerShell (esim. pwsh.exe tai powershell.exe).

Sen jälkeen voit avata uuden "Git"-nimisen terminaalin suoraan Visual Studion terminaalin +-alasvetovalik
 */