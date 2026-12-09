namespace ConfiguratoreVeicoli.Models
{
    // Classe immutabile: esito di un'operazione (riuscita sì/no + messaggio)
    public class Risultato
    {
        public bool Successo { get; }
        public string Messaggio { get; }

        public Risultato(bool successo, string messaggio)
        {
            Successo = successo;
            Messaggio = messaggio;
        }
    }
}