using ConfiguratoreVeicoli.Models;

namespace ConfiguratoreVeicoli.Services
{
    public class Configurazione
    {
        private Catalogo _catalogo;
        private List<string> _selezionati = new List<string>();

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


            List<string> daAggiungere = TrovaConDipendenze(codice);

            //controllo che tutte le dipendenze esistano nel catalogo 
            foreach (string c in daAggiungere)
            {
                if (!_catalogo.Esiste(c))
                {
                    return new Risultato(false, $"Impossibile aggiungere {codice}: richiede l'optional {c}, che non esiste nel catalogo.");
                }
            }

            //controllo incompatibilità
            foreach (string nuovo in daAggiungere)
            {
                //confronta ogni optional in arrivo (selezionato + dipendenze) con quelli già presenti
                foreach (string presente in _selezionati)
                {
                    if (_catalogo.AreIncompatible(nuovo, presente))
                    {
                        return new Risultato(false, $"Impossibile aggiungere {codice}: l'optional {nuovo} è incompatibile con {presente}, già presente nella configurazione.");
                    }
                }

                //confronta tutti gli optional in arrivo tra di loro
                foreach (string altro in daAggiungere)
                {
                    if (nuovo != altro && _catalogo.AreIncompatible(nuovo, altro))
                    {
                        return new Risultato(false, $"Impossibile aggiungere {codice}: gli optional {nuovo} e {altro} sono incompatibili tra loro.");

                    }
                }
            }
            List<string> aggiunti = new List<string>();

            foreach (string s in daAggiungere)
            {
                if (!_selezionati.Contains(s))
                {
                    _selezionati.Add(s);
                    aggiunti.Add(s);
                }
            }

            if (aggiunti.Count == 1)
            {
                return new Risultato(true, $"L'optional {aggiunti[0]} è stato aggiunto.");
            }

            return new Risultato(true, $"Gli optional {string.Join(", ", aggiunti)} sono stati aggiunti.");

        }

        public Risultato Rimuovi(string codice)
        {
            if (!_catalogo.Esiste(codice))
            {
                return new Risultato(false, $"L'optional {codice} non esiste.");
            }

            if (!_selezionati.Contains(codice))
            {
                return new Risultato(false, $"L'optional {codice} non è nella configurazione.");
            }

            List<string> daRimuovere = TrovaDipendenti(codice);

            foreach (string s in daRimuovere)
            {
                _selezionati.Remove(s);
            }

            if (daRimuovere.Count == 1)
            {
                return new Risultato(true, $"L'optional {daRimuovere[0]} è stato rimosso");
            }

            return new Risultato(true, $"Rimossi: {string.Join(", ", daRimuovere)}");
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

        private List<string> TrovaConDipendenze(string codice)
        {
            //leggo la lista "Richiede" dell'optional da aggiungere e di ciascuno di quelli trovati

            List<string> trovati = new List<string>();
            trovati.Add(codice);

            for (int i = 0; i < trovati.Count; i++)
            {
                if (_catalogo.Esiste(trovati[i]))
                {
                    Optional optional = _catalogo.Ottieni(trovati[i]);

                    foreach (string dipendenza in optional.Richiede)
                    {
                        if (!trovati.Contains(dipendenza))
                        {
                            trovati.Add(dipendenza);
                        }
                    }
                }
                    
            }

            return trovati;
        }

        private List<string> TrovaDipendenti(string codice) 
        {
            //scorro la lista di "Richiede" di ciascun optional inserito per vedere se dipende da quello che l'utente vuole rimuovere

            List<string> trovati = new List<string>();
            trovati.Add(codice);

            for ( int i = 0; i < trovati.Count; i++)
            {
                foreach (string selezionato in _selezionati)
                {
                    Optional optional =_catalogo.Ottieni(selezionato);

                    if (optional.Richiede.Contains(trovati[i]) && !trovati.Contains(selezionato))
                    {
                        trovati.Add(selezionato);
                    }
                }
            }

            return trovati;
        }

        public bool ESelezionato(string codice)
        {
            return _selezionati.Contains(codice);
        }
    }
}
