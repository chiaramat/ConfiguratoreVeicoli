using ConfiguratoreVeicoli.Models;
using System.Text.Json;

namespace ConfiguratoreVeicoli.Services
{
    public class Catalogo
    {
        private Dictionary<string, Optional> _elenco = new Dictionary<string, Optional>();


        public Catalogo(string percorsoFile)
        {

            string json = File.ReadAllText(percorsoFile);

            //ignorare maiuscole e minuscole (nel JSON c'è scritto codice, nel record Codice)
            JsonSerializerOptions options = new JsonSerializerOptions();
            options.PropertyNameCaseInsensitive = true;

            List<Optional>? lista = JsonSerializer.Deserialize<List<Optional>>(json, options);

            if (lista == null || lista.Count == 0)
            {
                throw new InvalidDataException("il catalogo è vuoto.");
            }

           
            foreach (Optional optional in lista )
            {
                if (_elenco.ContainsKey(optional.Codice))
                {
                    throw new InvalidDataException($"il codice {optional.Codice} compare più di una volta.");
                }
                _elenco.Add(optional.Codice, optional);
            }

        }

        public List<Optional> OttieniTutti()
        {
            return new List<Optional>(_elenco.Values);
        }

        public bool Esiste(string codice)
        {
            return _elenco.ContainsKey(codice);
        }

        public Optional Ottieni(string codice)
        {
            return _elenco[codice];
        }

        public bool AreIncompatible(string codiceA, string codiceB)
        {
            Optional a = Ottieni(codiceA);
            Optional b = Ottieni(codiceB);

            if (a.IncompatibileCon.Contains(codiceB) || b.IncompatibileCon.Contains(codiceA))
            {
                return true;
            }

            return false;

        }
    }
}
