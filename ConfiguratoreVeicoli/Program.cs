using ConfiguratoreVeicoli.Models;
using System.Text.Json;

string percorso = Path.Combine(AppContext.BaseDirectory, "catalogo.json");
string json = File.ReadAllText(percorso);

//per far mostrare il simbolo €
Console.OutputEncoding = System.Text.Encoding.UTF8;

//ignorare maiuscole e minuscole, perché nel JSON hai scritto codice e nel record Codice
JsonSerializerOptions options = new JsonSerializerOptions();
options.PropertyNameCaseInsensitive = true;

List<Optional>? catalogo = JsonSerializer.Deserialize<List<Optional>>(json, options);

if (catalogo == null)
{
    Console.WriteLine("Impossibile leggere il catalogo.");
    return;
}

Console.WriteLine("Optional disponibili:");

foreach (Optional optional in catalogo)
{
    Console.WriteLine($"{optional.Codice} - {optional.Descrizione} - {optional.Prezzo} €");
}