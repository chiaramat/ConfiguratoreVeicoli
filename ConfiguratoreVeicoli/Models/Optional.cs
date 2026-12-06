using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfiguratoreVeicoli.Models
{
    //con record rendo un dato (come l'optional del catalogo) immutibile durante l'esecuzione
    public record Optional(
        string Codice,
        string Descrizione,
        decimal Prezzo,
        List<string> Richiede,
        List<string> IncompatibileCon );

    
}
