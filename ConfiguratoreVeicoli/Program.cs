using ConfiguratoreVeicoli.Models;
using ConfiguratoreVeicoli.Services;


//per far mostrare il simbolo €
Console.OutputEncoding = System.Text.Encoding.UTF8;

string percorso = Path.Combine(AppContext.BaseDirectory, "catalogo.json");
Catalogo catalogo = new Catalogo(percorso);


if (catalogo == null)
{
    Console.WriteLine("Impossibile leggere il catalogo.");
    return;
}

Console.WriteLine("Optional disponibili:");

foreach (Optional optional in catalogo.OttieniTutti())
{
    Console.WriteLine($"{optional.Codice} - {optional.Descrizione} - {optional.Prezzo} €");
}

Configurazione configurazione = new Configurazione(catalogo);

Console.WriteLine(configurazione.Aggiungi("005").Messaggio);
Console.WriteLine(configurazione.Aggiungi("006").Messaggio);
Console.WriteLine(configurazione.Aggiungi("007").Messaggio);
Console.WriteLine(configurazione.Aggiungi("008").Messaggio);

Console.WriteLine("Selezionati:"); 
foreach (Optional optional in configurazione.OttieniSelezionati())
{
    Console.WriteLine($"{optional.Codice} - {optional.Descrizione}");
}
Console.WriteLine($"Totale: {configurazione.CalcolaTotale()} €");