# Configuratore di veicoli

Applicazione console in C# (.NET) per configurare un veicolo scegliendo gli optional, rispettando le dipendenze e le incompatibilità tra di loro.

## Come avviarlo

Aprire la soluzione in Visual Studio e premere F5.

Oppure da terminale, nella cartella della soluzione:

```
dotnet run --project ConfiguratoreVeicoli
```

## Cosa si può fare

Dal menu si possono visualizzare gli optional disponibili, aggiungerli o rimuoverli tramite il codice, vedere gli optional selezionati e il prezzo totale.

In aggiunta e rimozione si possono inserire più codici uno dopo l'altro. Per tornare al menu basta premere Invio senza scrivere niente.

## Struttura

- `Models` → le classi con i dati (`Optional`, `Risultato`)
- `Services` → la logica: `Catalogo` carica gli optional dal JSON, `Configurazione` gestisce le regole di aggiunta, rimozione e prezzo
- `UI` → il menu
- `catalogo.json` → l'elenco degli optional con prezzi, dipendenze e incompatibilità
- `Program.cs` → avvia il programma

Ho tenuto separata la logica dal menu: `Configurazione` non stampa niente, restituisce un `Risultato` con l'esito e il messaggio, e il menu si limita a mostrarlo.

## Regole

- Aggiungendo un optional vengono aggiunte in automatico anche le sue dipendenze, comprese quelle indirette.
- Le incompatibilità valgono in entrambi i sensi, anche se nel JSON sono scritte una volta sola.
- Prima di aggiungere qualcosa controllo tutto (dipendenze e incompatibilità). Se c'è un problema la configurazione resta com'era.
- Rimuovendo un optional vengono rimossi anche quelli che dipendevano da lui. Gli altri restano.
- Il prezzo totale è la somma degli optional selezionati, ognuno contato una volta.

## Modificare il catalogo

Gli optional e le regole stanno tutti in `catalogo.json`, quindi per aggiungerne uno o cambiare un vincolo basta modificare il file, senza toccare il codice. Esempio:

```json
{
  "codice": "004",
  "descrizione": "Pacchetto tecnologia",
  "prezzo": 800,
  "richiede": [ "001", "002" ],
  "incompatibileCon": []
}
```

Se il file manca, è scritto male, è vuoto o contiene codici ripetuti, il programma lo segnala all'avvio e si chiude.

## Cose che si potrebbero migliorare

- Controllare tutto il catalogo all'avvio (per esempio dipendenze verso codici che non esistono)
- Mostrare nei messaggi anche la descrizione degli optional, non solo il codice
- Permettere di inserire più codici insieme
- pulizia del terminale quando si seleziona un'opzione