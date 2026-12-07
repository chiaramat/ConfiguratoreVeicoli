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

            //ignorare maiuscole e minuscole, perché nel JSON hai scritto codice e nel record Codice
            JsonSerializerOptions options = new JsonSerializerOptions();
            options.PropertyNameCaseInsensitive = true;

            List<Optional>? lista = JsonSerializer.Deserialize<List<Optional>>(json, options);

            if (lista != null )
            {
                foreach (Optional optional in lista )
                {
                    _elenco.Add(optional.Codice, optional);
                }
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

            if (a.IncompatibileCon.Contains(codiceB))
            {
                return true;
            }

            if (b.IncompatibileCon.Contains(codiceA))
            {
                return true;
            }

            return false;

        }
    }
}
