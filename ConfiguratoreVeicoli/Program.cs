using ConfiguratoreVeicoli.Models;
using ConfiguratoreVeicoli.Services;
using ConfiguratoreVeicoli.UI;
using System.Text.Json;


//per far mostrare il simbolo €
Console.OutputEncoding = System.Text.Encoding.UTF8;

string percorso = Path.Combine(AppContext.BaseDirectory, "catalogo.json");
Catalogo catalogo;

try
{
    catalogo = new Catalogo(percorso);
}
catch (FileNotFoundException)
{
    Console.WriteLine($"Errore: file del catalogo non trovato ({percorso}).");
    return;
}
catch (JsonException)
{
    Console.WriteLine("Errore: il file del catalogo non è scritto correttamente. Controlla virgole, virgolette e parentesi.");
    return;
}
catch (InvalidDataException errore)
{
    Console.WriteLine($"Errore nel catalogo: {errore.Message}");
    return;
}

Configurazione configurazione = new Configurazione(catalogo);

Menu menu = new Menu (catalogo, configurazione);

menu.Avvia();