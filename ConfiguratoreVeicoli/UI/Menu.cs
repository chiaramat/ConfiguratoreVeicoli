using ConfiguratoreVeicoli.Models;
using ConfiguratoreVeicoli.Services;

namespace ConfiguratoreVeicoli.UI
{
    public class Menu
    {
        private Catalogo _catalogo;
        private Configurazione _configurazione;

        public Menu (Catalogo catalogo, Configurazione configurazione)
        {
            _catalogo = catalogo;
            _configurazione = configurazione;
        }

        public void Avvia()
        {
            bool continua = true;

            while (continua)
            {
                MostraOpzioni();
                string? scelta = Console.ReadLine();
                Console.WriteLine();

                switch (scelta)
                {
                    case "1":
                        MostraCatalogo();
                        break;

                    case "2":
                        AggiungiOptional();
                        break;

                    case "3":
                        RimuoviOptional();
                        break;

                    case "4":
                        MostraSelezionati();
                        break;

                    case "5":
                        MostraTotale();
                        break;

                    case "0":
                        continua = false;
                        Console.WriteLine("Arrivederci!");
                        break;

                    default:
                        Console.WriteLine("Scelta non valida. Si prega di inserire un numero da 0 a 5.");
                        break;

                }

                Console.WriteLine();
            }
        }

        private void MostraTotale()
        {
            Console.WriteLine($"Prezzo totale: {_configurazione.CalcolaTotale()} €");
        }

        private void MostraSelezionati()
        {
            List<Optional> selezionati = _configurazione.OttieniSelezionati();

            if (selezionati.Count == 0)
            {
                Console.WriteLine("La configurazione è vuota.");
                return;
            }
            else
            {
                Console.WriteLine("Optional selezionati:");

                foreach (Optional optional in selezionati)
                {
                    Console.WriteLine($"{optional.Codice} - {optional.Descrizione} - {optional.Prezzo} €");
                }

            }
        }

        private void RimuoviOptional()
        {
            while (true)
            {
                if (_configurazione.OttieniSelezionati().Count == 0)
                {
                    Console.WriteLine("La configurazione è vuota: non ci sono optional da rimuovere.");
                    return;
                }

                MostraSelezionati();
                Console.WriteLine();

                Console.Write("Inserisci il codice dell'optional da rimuovere oppure premi Invio per tornare al menu: ");
                string? codice = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(codice))
                {
                    return;
                }

                Console.WriteLine();
                Risultato risultato = _configurazione.Rimuovi(codice.Trim());
                Console.WriteLine(risultato.Messaggio);
                Console.WriteLine();
            }
            
        }

        private void AggiungiOptional()
        {
            while (true)
            {
                MostraNonSelezionati();
                Console.WriteLine();

                Console.Write("Inserisci il codice dell'optional da aggiungere oppure premi Invio per tornare al menu: ");
                string? codice = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(codice))
                {
                    return;
                }

                Console.WriteLine();
                Risultato risultato = _configurazione.Aggiungi(codice.Trim());
                Console.WriteLine(risultato.Messaggio);
                Console.WriteLine();
            }     
        }

        private void MostraCatalogo()
        {
            Console.WriteLine("Optional disponibili:");

            foreach (Optional optional in _catalogo.OttieniTutti())
            {
                Console.WriteLine($"{optional.Codice} - {optional.Descrizione} - {optional.Prezzo} €");
            }
        }

        private void MostraOpzioni()
        {
            Console.WriteLine("CONFIGURA IL TUO VEICOLO:");
            Console.WriteLine("1. Visualizza optional disponibili");
            Console.WriteLine("2. Aggiungi optional");
            Console.WriteLine("3. Rimuovi optional");
            Console.WriteLine("4. Visualizza optional selezionati");
            Console.WriteLine("5. Visualizza prezzo totale");
            Console.WriteLine("0. Esci");
            Console.Write("Scelta: ");
        }

        private void MostraNonSelezionati()
        {
            Console.WriteLine("Quale optional vuoi aggiungere?:");

            foreach (Optional optional in _catalogo.OttieniTutti())
            {
                if (!_configurazione.ESelezionato(optional.Codice))
                {
                    Console.WriteLine($"{optional.Codice} - {optional.Descrizione} - {optional.Prezzo} €");
                }
            }
        }
    }
}
