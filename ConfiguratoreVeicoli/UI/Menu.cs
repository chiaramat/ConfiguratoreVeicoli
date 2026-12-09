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
    }
}
