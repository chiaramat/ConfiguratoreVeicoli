using ConfiguratoreVeicoli.Models;

namespace ConfiguratoreVeicoli.Services
{
    public class Configurazione
    {
        private Catalogo _catalogo;
        private HashSet<string> _selezionati = new HashSet<string>();

        public Configurazione(Catalogo catalogo)
        {
            _catalogo = catalogo;
        }

        public Risultato Aggiungi(string codice)
        {
            if (!_catalogo.Esiste(codice))
            {
                return new Risultato(false, $"L'optional {codice} non esiste.");
            }

            if (_selezionati.Contains(codice))
            {
                return new Risultato(false, $"L'optional {codice} è già nella configurazione.");
            }

            _selezionati.Add(codice);

            return new Risultato(true, $"L'optional {codice} è stato aggiunto.");

        }

        public List<Optional> OttieniSelezionati()
        {
            List<Optional> lista = new List<Optional>();

            foreach (string codice in _selezionati)
            {
                lista.Add(_catalogo.Ottieni(codice));
            }

            return lista;
        }

        public decimal CalcolaTotale ()
        {
            decimal totale = 0;

            foreach (string codice in _selezionati)
            {
                totale += _catalogo.Ottieni(codice).Prezzo;
            }

            return totale;
        }
    }
}
