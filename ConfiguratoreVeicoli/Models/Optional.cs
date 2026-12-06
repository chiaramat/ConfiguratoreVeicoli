using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfiguratoreVeicoli.Models
{
    public record Optional(
        string Codice,
        string Descrizione,
        decimal Prezzo,
        List<string> Richiede,
        List<string> IncompatibileCon );

    
}
