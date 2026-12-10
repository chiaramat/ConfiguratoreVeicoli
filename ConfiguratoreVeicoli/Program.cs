using ConfiguratoreVeicoli.Models;
using ConfiguratoreVeicoli.Services;
using ConfiguratoreVeicoli.UI;


//per far mostrare il simbolo €
Console.OutputEncoding = System.Text.Encoding.UTF8;

string percorso = Path.Combine(AppContext.BaseDirectory, "catalogo.json");
Catalogo catalogo = new Catalogo(percorso);

if (catalogo == null)
{
    Console.WriteLine("Impossibile leggere il catalogo.");
    return;
}

Configurazione configurazione = new Configurazione(catalogo);

Menu menu = new Menu (catalogo, configurazione);

menu.Avvia();