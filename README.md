# amusement-park-digital-lines
Her skal du lage et digitalt kø-system som skal brukes i alle fornøyelsesparker i hele landet. Prosjektet du laster ned her inneholder et skjell for å håndtere kommandoer og teste applikasjonen din. Følgende funksjonalitet er minimum for dette digitale køsystemet:

- Printe ut en liste over alle attraksjonene i parken, og hvor lang ventetid det er på hver av dem
- Sjekke om du du er høy eller gammel nok til å kjøre en gitt attraksjon
- Stille deg i den digitale køen til en attraksjon
- Forlate den digitale køen til en attraksjon
- Sjekke om det er din tur på noen av attraksjonene
- Utføre en attraksjon der det er din tur

Hver av disse implementeres som en egen kommando-klasse (se info nedenunder om hva dette betyr), og du står fritt til å implementere fler enn disse kommandoene.

## Startkoden du har fått
Under denne fanen finner du informasjon om startkoden du laster ned i dette repositoriet. Disse er beskrevet i underfaner for hvert namespace i prosjektet

### AmusementParkDigitalLines
Dette er rot-namespacet for prosjektet, og inneholder foreløpig to klasse-filer: `Program.cs` og `AmusementPark.cs`. 
- `Program.cs` er satt opp for å håndtere input du bruker når du tester, og du burde __*ikke endre denne eller legge til noe kode her*__. 
- `AmusementPark.cs` er en tom placeholder-klasse der du kan legge inn det du vil, for eksempel en samling med attraksjoner. Alle kommandoer får automatisk samme instans av `AmusementPark`-klassen, så denne kan du bruke for å binde programmet ditt sammen.

### AmusementParkDigitalLines.CLI
Dette er klassene som håndterer kommandoene du skriver når du tester programmet, og __*burde ikke røres*__.

### AmusementParkDigitalLines.Commands
Denne mappen/namespacet inneholder de tilgjengelige kommandoene man kan skrive inn når man kjører programmet. Foreløpig er dette kun en kommando: `HelpCommand`. Denne kan brukes som eksempel, men det viktige å merke seg er at hver Kommando du legger til, må implementere `ICommando`-interfacet som ligger i `AmusementParkDigitalLines.CLI`. Dette vil gjøre at du får tilgang til den korrekte instansen av `AmusementPark`-klassen, og at kommandoen dukker opp når du kjører programmet. 

Hver Kommando du legger til kan ha en liste med parametere. For eksempel kan en kommando for å bli med i den digitale køen for en attraksjon ha formen `join_line -attraction Thundercoaster`. Da må Kommando-klassen for denne kommandoen ha `CommandName` satt til `join_line` ha en parameter i parameterlisten sin som heter `attraction`.

For ordens skyld: `HelpCommand` klassen vil også fange opp alle nye kommandoer, og du trenger ikke endre denne klassen for at de nye kommandoene skal dukke opp når du skriver help. 

Lykke til!!