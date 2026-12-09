namespace ConfiguratoreVeicoli.Models
{
    // Classe immutabile: i valori si impostano solo nel costruttore
    // e dopo la creazione non si possono più modificare.
    public class Optional
    {
        public string Codice { get; }
        public string Descrizione { get; }
        public decimal Prezzo { get; }
        public IReadOnlyList<string> Richiede { get; }
        public IReadOnlyList<string> IncompatibileCon { get; }

        public Optional(string codice, string descrizione, decimal prezzo, IReadOnlyList<string> richiede, IReadOnlyList<string> incompatibileCon)
        {
            Codice = codice;
            Descrizione = descrizione;
            Prezzo = prezzo;
            Richiede = richiede;
            IncompatibileCon = incompatibileCon;
        }
    }
}