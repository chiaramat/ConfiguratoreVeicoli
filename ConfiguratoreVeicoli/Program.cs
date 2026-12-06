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