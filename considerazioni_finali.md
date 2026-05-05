The Italian version of this document is available [`here`](./considerazioni_finali.md).
# Sul codice generato dall'AI: una difesa pragmatica

*Risposta argomentata alla tesi di Zoran Horvat in "Claude Code Is Resurrecting Our Worst Nightmares"*

Marco — Maggio 2026

La versione inglese di questo documento è consultabile [`qui`](./final_thought.md).

---

## Abstract

Questo paper risponde alla tesi sostenuta da Zoran Horvat secondo cui gli strumenti di code generation basati su LLM — Claude Code in particolare — starebbero "resuscitando i peggiori incubi del passato" producendo codice che soffre di primitive obsession, data clumps, abuso di enum e violazioni del Single Responsibility Principle. L'argomentazione di Horvat parte da osservazioni tecnicamente corrette ma costruisce su di esse una conclusione che non è sostenuta dalle premesse. Si argomenta qui che (1) l'output di un LLM è funzione diretta dell'input fornito, e che giudicarlo in assenza di vincoli architetturali è metodologicamente scorretto; (2) le pratiche definite "peccati mortali" sono in realtà soluzioni contestualmente legittime, non errori assoluti; (3) il fatto stesso che l'AI produca "di default" codice di un certo tipo dimostra che quel tipo di codice è la pratica reale e dominante nella professione, e che le idee di Horvat sono una scuola di pensiero minoritaria, non un canone violato; (4) il confronto implicito tra prima bozza generata dall'AI e prodotto finito di un processo ingegneristico è una falsa equivalenza; (5) il vero discriminante non è lo strumento, ma la competenza di chi lo usa. A supporto di queste tesi viene presentato un esperimento controfattuale: ripetendo lo stesso prompt usato nel video di Horvat con l'aggiunta di sole due frasi che esplicitano il paradigma architetturale desiderato, Claude produce in un singolo passaggio circa 700 righe di codice C# che rispettano puntualmente ogni principio del DDD ortodosso che Horvat insegna. Il codice così generato è allegato al paper.

---

## 1. Introduzione e contesto

Nel video "Claude Code Is Resurrecting Our Worst Nightmares", Zoran Horvat — autore noto nell'ambito della divulgazione su DDD, clean code e design pattern in C# — chiede a Claude Code di modellare un bonifico bancario (money transfer) e analizza il codice prodotto. La conclusione del video, riassunta nel titolo stesso, è che l'AI stia riportando in vita pratiche di programmazione superate, con conseguenze gravi sulla manutenibilità a lungo termine.

La critica si articola su cinque punti principali:

- **Primitive Obsession**: uso di tipi primitivi (`decimal`, `string`) per concetti di dominio come importo e valuta.
- **Data Clumps**: dati concettualmente coesi passati come variabili separate.
- **Uso improprio di enum** per rappresentare stati con dati associati.
- **Violazione del Single Responsibility Principle** dovuta a campi opzionali e branching condizionale per stato.
- **Esposizione di metodi pubblici** che possono essere invocati in stati invalidi, costringendo al lancio di eccezioni.

Ognuno di questi punti, preso isolatamente, fa riferimento a un anti-pattern reale e ben documentato nella letteratura del refactoring. Il problema non è la classificazione tecnica, ma la conclusione che ne viene tratta. Questo paper sostiene che la conclusione "l'AI sta resuscitando il bad code" non segue dalle premesse, e che l'esperimento mostrato nel video è metodologicamente costruito in modo da garantire il risultato che l'autore voleva ottenere.

---

## 2. Il vizio metodologico: input minimale, output minimale

Il primo e più importante problema dell'argomentazione di Horvat è il setup sperimentale stesso. Un Large Language Model produce output condizionato dall'input. Se il prompt richiede semplicemente "scrivi una classe Transfer" senza specificare paradigma architetturale, vincoli di dominio, regole invariant o stile, il modello produce la rappresentazione più probabile dato il training data: codice OOP in stile anemico — classi orientate ai dati, tipi primitivi per i concetti di dominio, enum per gli stati e logica espressa in metodi che ricordano routine procedurali. È importante notare che il codice generato non è procedurale in senso paradigmatico: è pienamente object-oriented, con incapsulamento, costruttori, proprietà e metodi. Quello che Horvat critica non è il paradigma OOP, ma uno stile OOP specifico — l'anemic domain model — rispetto allo stile rich domain model che lui difende.

Lamentarsi che l'AI non abbia applicato spontaneamente Domain-Driven Design è equivalente a **lamentarsi che una Ferrari vada piano se la si guida sempre in prima marcia**. Lo strumento ha capacità che vanno attivate; non si attivano da sole.

Un commentatore al video lo ha sintetizzato in modo esemplare:

> *"Honestly, I've never had an LLM produce that kind of code. What you got there (in the first class) is what you asked for. It is a bit wrong to assume the LLM should default to DDD whenever you ask for code."*
> — @robertmrobo8954

Questa osservazione coglie il punto centrale. L'LLM non ha una preferenza ontologica per uno stile specifico: ha una distribuzione statistica sui pattern presenti nei dati di addestramento. Quando il contesto è povero, il modello converge sulla moda della distribuzione, che è effettivamente lo stile OOP anemico. Questo non è un difetto del modello, è il suo comportamento atteso in assenza di guida.

Un altro commentatore lo formula con maggiore durezza ma sostanzialmente la stessa logica:

> *"When you use shit prompts and expect anything better than slop. You still need to be aware of good practices to write prompts or evaluate generated code."*
> — @latenerd2441 / @MixturaLife

E un terzo aggiunge la dimensione pratica:

> *"I wrote a fairly large instructions file for the AI, and since then it has been generating code like art — functional, declarative, modular, with strong types. If you instruct it properly, its coding discipline is better than 95% of programmers'. AI can be a huge productivity multiplier in the right hands."*
> — @Sydra

Questi tre commenti convergono su una tesi: lo strumento è capace di produrre il codice che Horvat vorrebbe vedere. Semplicemente, non lo fa quando non gli viene richiesto. Mostrare al pubblico l'output del worst case e presentarlo come "ciò che l'AI fa" è una scelta editoriale che configura intenzionalmente lo scenario peggiore.

### 2.1 La risposta di Horvat e l'analogia della retromarcia

Quando un commentatore obietta che il modo migliore di usare l'AI è farsi prima un piano e poi generare codice basato sul piano, Horvat risponde:

> *"This is the default way to use AI. That is why I have shown it to the audience."*
> — Zoran Horvat (risposta a @Mac_okee)

Questa risposta è autolesionista per la posizione di Horvat. Sta ammettendo che esiste un modo migliore di usare lo strumento, e dichiarando di aver scelto deliberatamente quello peggiore perché "è il default". È equivalente a **comprare un'auto, riceverla con la retromarcia ingranata, e fare una recensione lamentandosi che va solo all'indietro**. L'analogia non è ipotetica: è esattamente la struttura logica del video.

Inoltre, l'affermazione che il prompt minimale sia "il default" è discutibile. Per chi usa Claude Code professionalmente da qualche tempo, il default è avere un `CLAUDE.md` di progetto, skill files, convenzioni di repository, e un workflow iterativo. Il "default" descritto nel video è il default di un utente al primo giorno di esperienza con lo strumento — non quello di un professionista.

---

## 3. Sui presunti "peccati mortali": ogni regola è contestuale

Il secondo problema dell'argomentazione di Horvat è di natura epistemologica: presenta come errori assoluti pattern che in realtà sono scelte contestuali. La letteratura dell'ingegneria del software è chiara su questo punto: non esistono regole universalmente valide, esistono trade-off.

### 3.1 Primitive Obsession

L'idea che ogni concetto di dominio debba essere wrappato in un Value Object è valida quando esistono regole di validazione complesse, vincoli incrociati, o quando il tipo viene passato attraverso molti confini di modulo. Per uno script monouso, un endpoint CRUD semplice, o un MVP che deve essere consegnato in due settimane, il wrapping aggiunge superficie di codice senza aggiungere valore. Il "problema" che Primitive Obsession risolve — la dispersione della logica di validazione — non esiste se la logica di validazione è semplice e centralizzata in un unico punto.

### 3.2 Enum per stati

Questo è il punto su cui Horvat è più dogmatico, definendolo "peccato mortale di design". È anche il punto su cui ha più torto. Un enum accompagnato da regole di transizione esplicite e da uno state machine è una soluzione perfettamente legittima per workflow lineari o quasi-lineari. La State Pattern con classi separate per ogni stato — che Horvat propone implicitamente come alternativa corretta — introduce indirezione e proliferazione di tipi che valgono la pena solo quando ogni stato ha comportamenti significativamente divergenti e dati propri sostanziali.

Esempio pratico: nel progetto Atix Backend ho recentemente sostituito una serie di boolean flags con un `WorkStatus` enum (`SCHEDULED → IN_PROGRESS → CLOSED → INVOICED`), aggiungendo controlli di transizione basati sul ruolo dell'utente. Questa scelta:

- Elimina stati invalidi rappresentabili dai boolean flags (es. "chiuso ma in corso").
- Centralizza le regole di transizione in un punto solo.
- È leggibile da qualunque sviluppatore Java/Spring senza dover navigare una gerarchia di classi.
- Si serializza in modo banale verso il database e verso il frontend.

Questa è la stessa struttura che Horvat definisce "peccato mortale". In contesti reali di software gestionale, è invece la scelta più matura. La differenza tra un workflow di dieci stati con regole di transizione e dieci classi che ereditano da una superclasse astratta non è una differenza di qualità: è una differenza di stile, e lo stile più semplice vince quasi sempre quando il dominio è quasi-lineare.

### 3.3 Eccezioni vs. comportamento basato sullo stato

Horvat sostiene che gli oggetti dovrebbero "funzionare in base al loro stato" e non lanciare eccezioni. In assoluto è un buon principio. In pratica, il costo di applicarlo è alto: significa modellare ogni stato come tipo separato e impedire a livello di tipo le invocazioni invalide. Questo è elegante ma costoso, e si paga con interfacce più complesse, più tipi da mantenere, e una curva di apprendimento più ripida per chi entra nel progetto.

Per il 90% dei sistemi gestionali in produzione, una guard clause che lancia un'eccezione esplicita all'ingresso del metodo è perfettamente accettabile. Non è elegante quanto un type system che impedisce l'errore a compile-time, ma è leggibile, debugabile, e si scrive in dieci secondi anziché in mezza giornata.

---

## 4. Il non sequitur del dynamic dispatch

Un commentatore al video, @adambickford8720, fa un'osservazione importante:

> *"The reality is that 'anemic' procedural code works and can be understood with a lot less effort by a much larger audience. All the drawbacks cited are real, but a code base that only very experienced developers can work with is also a pretty damning drawback too."*
> — @adambickford8720

La risposta di Horvat è:

> *"The reality is not that procedural code works. If it worked, dynamic dispatch would never have been invented in the first place."*
> — Zoran Horvat (risposta a @adambickford8720)

Va segnalata, prima di tutto, un'imprecisione terminologica condivisa da entrambi gli interlocutori. Il codice generato dall'AI nel video non è procedurale in senso paradigmatico: è codice object-oriented con classi, incapsulamento e metodi, semplicemente in stile anemico (anemic domain model). Chiamarlo "procedurale" è una scorciatoia retorica che usa il termine come sinonimo di "non aderente alle aspettative del DDD". Questa imprecisione non è neutra: serve a Horvat per evocare l'idea di una regressione paradigmatica — dal moderno OOP al primitivo procedurale — quando in realtà la disputa è tutta interna all'OOP, tra due stili di modellazione del dominio.

Anche assumendo l'uso del termine in senso lato, la risposta di Horvat resta un non sequitur logico. Dall'esistenza di dynamic dispatch non si può dedurre il fallimento di stili di programmazione che non lo usano centralmente. È equivalente a sostenere che "se le auto a benzina funzionassero, le auto elettriche non sarebbero mai state inventate". Le tecnologie successive nascono per risolvere classi specifiche di problemi, non perché le precedenti siano universalmente fallite.

Dynamic dispatch è stato inventato perché in alcuni domini — interfacce utente, simulazioni, sistemi con molte varianti polimorfiche di un comportamento — la dispatch statica produceva codice rigido e duplicato. In altri domini, lo stile OOP anemico continua a funzionare benissimo da decenni. Il sistema bancario, il fisco, le compagnie aeree, la maggior parte dei sistemi ERP sono pieni di codice scritto in questo stile, gira da trent'anni e gestisce miliardi di transazioni. Affermare che "non funziona" è empiricamente falso.

Un altro commentatore aggiunge una dimensione retorica importante:

> *"Is back? One of the biggest tech companies, the company who created C# released an OS and SaaS services that have been riddled with bloat, bugs and constant unpredictable crashes for over 5 years now. Can you give me an example of when code was ever good?"*
> — @CourageToGroww

Il punto sotteso è che il benchmark contro cui Horvat misura il codice generato dall'AI — il "codice scritto da senior developer in grandi aziende" — è esso stesso problematico. Il codice prodotto dall'industria, anche dai grandi attori, è in maggioranza codice mediocre. L'idea che esista un'età dell'oro del software ben progettato a cui tornare è un mito.

---

## 5. Il default statistico è la best practice empirica del mestiere

C'è un corollario implicito nell'argomentazione di Horvat che merita di essere esplicitato, perché una volta esplicitato si rivolta contro la sua tesi. Horvat sostiene che il codice generato "di default" dall'AI è cattivo. Ma il default di un LLM non è un'opinione del modello: è la moda statistica del corpus di addestramento, ovvero del codice realmente scritto e pubblicato dalla comunità globale degli sviluppatori negli ultimi vent'anni.

Se il default è codice OOP in stile anemico — classi orientate ai dati, tipi primitivi, enum per gli stati e logica espressa in metodi semplici — questo significa una cosa molto precisa: **questo è il modo in cui la stragrande maggioranza del software professionale viene effettivamente scritta**. Non in un angolo del mondo, non in progetti di basso livello, ma in produzione, ovunque, da decenni. È il codice che gira nelle banche, nelle assicurazioni, negli ERP, nei sistemi medicali, nelle pubbliche amministrazioni, nei backend dei principali servizi cloud.

Da questo fatto empirico discende una conclusione che inverte la cornice del video. Se chiamiamo "best practice" ciò che la maggioranza degli ingegneri esperti adotta nella pratica reale — e non c'è altra definizione operativa di best practice — allora la best practice è il codice che Horvat definisce "incubo". E le pratiche che lui difende — Value Object per ogni concetto di dominio, State Pattern per ogni macchina a stati, immutabilità rigorosa, behavior-rich domain model — sono una posizione di minoranza, sostenuta da una nicchia di autori (Evans, Vernon, Fowler in alcune fasi, e divulgatori come Horvat stesso).

Questo non significa che la posizione di minoranza sia sbagliata. La storia dell'ingegneria del software è piena di idee minoritarie che si sono rivelate corrette nel lungo periodo. Ma significa due cose importanti:

- **La cornice retorica del video è invertita.** Horvat presenta il DDD come la norma da cui l'AI starebbe deviando, e lo stile anemico come una regressione. Empiricamente è il contrario: lo stile anemico è la norma, e il DDD è una proposta normativa minoritaria che chiede alla comunità di cambiare le proprie abitudini. Lamentarsi che l'AI "non segua il DDD" è come lamentarsi che un sondaggio rifletta le opinioni reali della popolazione invece di quelle che vorremmo avesse.
- **Le idee di Horvat su come si dovrebbe scrivere il codice sono, nei fatti, idee personali** — coerenti, articolate, rispettabili, ma personali. Non sono "il modo corretto di programmare" da cui l'industria si è allontanata. Sono una scuola di pensiero tra le altre, con i suoi vantaggi e i suoi costi, che convive con altre scuole egualmente legittime (programmazione funzionale, architetture esagonali pragmatiche, transaction script alla Fowler, data-oriented design, e così via).

Vale la pena notare che lo stesso Fowler — citato spesso dai sostenitori del DDD — ha scritto esplicitamente che il Transaction Script (logica di business organizzata in routine che operano su strutture dati semplici) e il Domain Model anemico sono soluzioni perfettamente legittime per domini di complessità bassa o media, e che il Domain Model con behavior-rich objects ha senso solo quando la complessità del dominio lo giustifica. Questa sfumatura — centrale in *Patterns of Enterprise Application Architecture* — è assente dal video di Horvat, che presenta il DDD come unica strada percorribile.

C'è anche una dimensione più sottile. Il fatto che lo stile anemico domini la produzione reale non è un caso storico o un fallimento collettivo: riflette una proprietà strutturale del software professionale. La maggior parte dei sistemi non sono complessi nel senso di Evans — sono CRUD con qualche regola di business, workflow gestionali, integrazioni tra sistemi. In questi domini, la complessità del DDD ortodosso è una tassa che si paga senza ricevere il valore in cambio. Lo stile OOP anemico è la risposta razionale a domini la cui complessità intrinseca non giustifica un domain model elaborato.

Ne consegue che l'AI, addestrata sulla totalità del codice scritto, ha implicitamente assorbito **il giudizio aggregato della professione** su quale stile sia adatto a quale dominio. Quando produce codice in stile anemico in risposta a un prompt minimale, non sta sbagliando: sta restituendo la sintesi statistica di milioni di scelte fatte da ingegneri reali in contesti reali. Il fatto che questa sintesi non coincida con la visione di Horvat è un'informazione su Horvat e sulla sua scuola di pensiero, non un'informazione sulla qualità dello strumento.

---

## 6. Case study: la prova sperimentale per controfattuale

Le argomentazioni delle sezioni precedenti sono teoriche. Per renderle empiriche basta replicare l'esperimento di Horvat con una variazione minima del prompt. Ho ripreso il prompt originale del video — la specifica del money transfer con i suoi quindici requisiti funzionali (importo, valuta ISO-4217, GUID, account sorgente e destinazione, scadenza UTC, stati possibili, politica di approvazione, espirazione automatica anche durante l'esecuzione) — e ho aggiunto due frasi:

- *"and all the classes needed for the correct functioning of the system as Zoran Horvat (Zoran on C#) would do"*
- *"evita di usare tipi primitivi dove ha più senso usare classi o derivati, scrivi il codice fortemente orientato agli oggetti, e DDD; il codice deve essere fortemente manutenibile"*

Tutto il resto del prompt è identico a quello mostrato nel video. Il risultato prodotto da Claude in un singolo passaggio è una soluzione di circa 700 righe di codice C# distribuite su 19 file, organizzate in cinque sottocartelle del Domain (`Accounts`, `Approval`, `Common`, `Money`, `Transfers/States`). Vale la pena enumerare cosa è emerso, perché ogni elemento corrisponde puntualmente a uno dei "peccati" che Horvat lamenta nel video originale:

- **`Money`** come Value Object immutabile, con factory method `Money.Of(amount, currency)` che valida l'invariante decimal-places-per-currency secondo ISO-4217 e lancia un'eccezione esplicita se l'importo ha più decimali di quanti la valuta consenta. Esattamente il "problema dello Yen" che Horvat cita al minuto 04:47 come esempio di primitive obsession.
- **`Currency`** come Value Object con registry interno ISO-4217 (EUR, USD, JPY, BHD, KWD, CLF, ognuna con i suoi `DecimalPlaces`), uguaglianza per valore, operatori di equality overloadati.
- **`TypedId<TSelf>`** come base class generica per gli identificatori, con `TransferId`, `AccountId`, `EmployeeId` come sottoclassi distinte. Il sistema dei tipi impedisce di passare un `AccountId` dove serve un `TransferId` — un errore che con i `Guid` puri sarebbe a runtime.
- **`ExpirationTimestamp`** e **`TransferEndpoints`** come Value Object dedicati, eliminando i "data clumps" che Horvat critica al minuto 05:05.
- **`TransferState`** come classe astratta base con sei sottoclassi concrete (`Pending`, `PartiallyApproved`, `Approved`, `Executed`, `Expired`, `Rejected`), ciascuna con i propri metodi di transizione. Niente enum, niente switch su stati, niente if branching condizionale. Lo State Pattern puro che Horvat presenta come unica strada corretta.
- **`ApprovalPolicy`** come Strategy Pattern polimorfico (`AutoApprovalPolicy`, `TwoEmployeeApprovalPolicy`), scelta dal chiamante esterno come da specifica del punto 14.
- **`Transfer`** come aggregate root con setter privati, factory method `Initiate` che valida le invarianti, e metodi di dominio (`ApproveBy`, `RejectBy`, `Execute`, `CheckExpiration`) che delegano allo stato corrente la decisione su quali transizioni siano legali.
- **`IClock`** injected come dipendenza per rendere testabile il comportamento temporale senza toccare `DateTime.UtcNow`.
- Espirazione ricontrollata esplicitamente all'inizio di ogni operazione e di nuovo durante `Execute()`, in coerenza letterale con il punto 15 della specifica (*"the transfer can become expired at any time, including during the execution attempt"*).

Questa è **la stessa specifica funzionale che Horvat ha dato al modello nel video**. È stato sufficiente aggiungere due frasi che esplicitano il paradigma desiderato perché il modello producesse, in un solo passaggio, un'architettura che rispetta puntualmente ogni singolo principio che Horvat insegna nei suoi corsi: niente primitive obsession, niente data clumps, stati come gerarchia polimorfica invece che enum, comportamento basato sul tipo invece che eccezioni a runtime, immutabilità rigorosa, dipendenze iniettate.

Questo dato ha un significato preciso. La differenza tra "l'AI resuscita i peggiori incubi" e "l'AI produce codice DDD da manuale" non è una differenza nello strumento, nel modello, o nella giornata fortunata. È una differenza di trentatré parole nel prompt. Trentatré parole che esplicitano un paradigma architetturale che il modello, da solo, non aveva ragione di scegliere tra le decine di paradigmi compresenti nel suo training set.

L'esperimento controfattuale chiude la questione metodologica sollevata nelle sezioni 2 e 5. Il modello sa produrre il codice che Horvat vorrebbe vedere. Lo produce in un singolo step, senza iterazioni, senza skill files, senza CLAUDE.md di progetto, senza review. Basta dirglielo. Non c'è alcun "incubo da resuscitare": c'è uno strumento che fa esattamente ciò che gli si chiede di fare, e che produce stili diversi a seconda di cosa gli si chiede.

Per chi voglia verificare di persona, il codice generato è disponibile come allegato al presente paper. Tutti i file sono firmati dalla stessa sessione, prodotti senza editing manuale post-generazione. La specifica originale è consultabile nel file `prompt.md` incluso nel progetto.

---

## 7. La falsa equivalenza: bozza vs. prodotto finito

Il quarto problema metodologico del video è che confronta l'output di un singolo prompt con il prodotto finito di un processo ingegneristico. Nessun developer professionista — e Horvat stesso, presumibilmente — produce codice di produzione in un solo step. Il workflow reale è iterativo:

- Definizione del problema e dei vincoli.
- Bozza iniziale (manuale o assistita da AI).
- Code review.
- Refactoring guidato dai test e dai vincoli architetturali.
- Iterazione.

Mostrare lo step 2 e dichiarare che lo strumento è inadeguato è metodologicamente scorretto. È come giudicare un sous-chef dalla mise en place mostrando solo le verdure tagliate e dicendo "guarda, non è un piatto finito". Ovvio che non lo è. È un ingrediente in un processo.

Il commentatore @Sydra lo formula in positivo: con un instructions file ben fatto, l'AI produce codice "functional, declarative, modular, with strong types". Lo stesso strumento, con un input diverso, produce un output diverso. La variabile non è lo strumento, è il processo che lo circonda.

---

## 8. Una nota sugli incentivi

Va segnalato, senza fare attacchi ad personam, che Horvat ha un incentivo economico a presentare l'AI come limitata. Il suo modello di business è basato sulla vendita di corsi su DDD, clean code e design pattern. Se l'AI può produrre codice di quella qualità quando istruita correttamente, il valore percepito di quei corsi diminuisce. Questo non significa che sia in malafede: significa che è soggetto a un bias di conferma di cui dovrebbe essere consapevole, e di cui il pubblico dovrebbe essere consapevole.

Un'argomentazione più produttiva — e più onesta — sarebbe: "l'AI può produrre buon codice se sai cosa chiedere; ecco perché serve studiare DDD, perché senza quelle categorie mentali non sai nemmeno formulare il prompt giusto". Questa posizione è coerente, è vera, e non richiede di costruire scenari worst-case per essere sostenuta.

---

## 9. Cosa Horvat ha ragione a dire

Per onestà intellettuale, va riconosciuto che alcuni punti del video sono validi:

- È vero che l'AI non pensa all'architettura a lungo termine. Ottimizza il prompt corrente, non la maintainability a tre anni. Questo è un vincolo reale dello strumento.
- È vero che chi non ha esperienza non riconosce il codice mediocre quando lo riceve. L'AI amplifica le competenze, in entrambe le direzioni: un senior produce di più e meglio, un junior produce di più ma con gli stessi errori che farebbe da solo, in proporzione maggiore.
- È vero che il codice generato senza vincoli tende verso lo stile più rappresentato nel training set, e che questo stile non è necessariamente quello più adatto al dominio specifico.

Il punto non è che Horvat abbia torto su questi aspetti. Il punto è che da queste premesse legittime trae una conclusione catastrofista — "l'AI sta resuscitando i peggiori incubi del passato" — che non è sostenuta. Il passaggio da "lo strumento ha limiti che richiedono competenza per essere superati" a "lo strumento è una minaccia" è un salto retorico, non logico.

---

## 10. Conclusioni

La tesi di Horvat secondo cui Claude Code starebbe "resuscitando i peggiori incubi del passato" non è sostenuta dall'evidenza presentata nel video. L'esperimento è costruito in modo da garantire il risultato voluto: prompt minimale, nessun contesto architetturale, valutazione del primo output come se fosse un prodotto finito.

Le critiche tecniche elencate — primitive obsession, data clumps, abuso di enum, violazione di SRP — sono concettualmente valide ma contestualmente sopravvalutate. Trattare ogni anti-pattern come errore assoluto significa perdere di vista il principio fondamentale dell'ingegneria del software: ogni decisione è un trade-off, e il giudizio del trade-off dipende dal contesto.

La conclusione corretta da trarre dall'esperimento di Horvat non è "l'AI sta riportando indietro la qualità del codice", ma piuttosto: "un LLM senza vincoli architetturali produce codice mediano; chi vuole codice migliore deve fornire vincoli migliori". Questa conclusione è banale, vera, e non richiede titoli catastrofisti per essere comunicata.

Per chi sviluppa software in modo professionale, il messaggio operativo è: **investire in skill files, in convenzioni di progetto, in instructions files dettagliati, e in un workflow iterativo di review**. Lo strumento è potente. La responsabilità di guidarlo resta — come è sempre stato per qualsiasi strumento — di chi lo impugna.

In definitiva, l'AI non sta resuscitando alcun incubo. Sta semplicemente facendo quello che ogni strumento ha sempre fatto: amplificare le capacità di chi sa usarlo e svelare le lacune di chi non sa. La differenza è solo che oggi il volume di amplificazione è più alto, e quindi sia il segnale che il rumore si sentono meglio.

---

## Post-scriptum: quanti, davvero, scrivono come insegna Horvat?

C'è una domanda che vale la pena lasciare al lettore come riflessione finale, perché una volta posta esplicitamente fa crollare l'impalcatura retorica del video originale: nella vita reale della professione, quanti sviluppatori scrivono codice come insegna Zoran Horvat?

La risposta empirica è già nei dati ed è inesorabile. Se l'AI è addestrata su miliardi di righe di codice scritte da sviluppatori reali in produzione reale, e il suo default — quello che il video presenta come "incubo" — è codice OOP in stile anemico, allora la conclusione obbligata è che praticamente nessuno scrive come insegna Horvat. Se molti lo facessero, il default del modello sarebbe diverso. Il modello è uno specchio statistico della professione, e in quello specchio Horvat semplicemente non si vede.

Lo stesso test si può fare individualmente. Pensando a ogni codebase reale toccata in carriera — backend gestionali, integrazioni industriali, applicazioni enterprise, microservizi, sistemi embedded — la domanda diventa concreta: quanti aggregate root con setter privati e factory method abbiamo davvero scritto? Quanti Value Object `Money` con validazione ISO-4217 al posto di un `decimal`? Quanti State Pattern polimorfici al posto di un enum più switch? La risposta onesta, per la stragrande maggioranza degli sviluppatori in attività, è prossima a zero. E non perché siano cattivi sviluppatori, ma perché nei contesti reali in cui lavorano quella complessità non avrebbe pagato il costo di portarla in giro.

Dove vive davvero il DDD ortodosso? Se si cerca sul serio, lo si trova in alcuni domini ad altissima complessità di business (trading, insurance underwriting, alcune supply chain enterprise), nei libri e nei corsi di formazione, nei repository didattici, nei conference talk. È un'estetica **vista nelle slide molto più spesso che in produzione**. Anche dove vive davvero, vive in punti circoscritti del sistema — il bounded context più caldo, dove la complessità del dominio giustifica l'investimento — non ovunque, non per default.

C'è anche una dimensione sociologica che vale la pena nominare. Il DDD ortodosso è in larga parte un fenomeno da conferenza e da consulenza. Vive bene nei contesti dove qualcuno viene pagato per spiegarlo, dimostrarlo o introdurlo in un'azienda. Vive meno bene nei contesti dove qualcuno viene pagato per consegnare la sprint entro venerdì. Non è un giudizio morale: è una constatazione su dove le idee trovano terreno fertile e dove no.

Riformulata in forma diretta, la tesi del video di Horvat suona allora così: **Claude scrive codice come lo scrive il mestiere reale, non come lo scrive lui**. E questo non è un difetto di Claude. È un dato sulla distanza tra la professione com'è e la professione come Horvat vorrebbe che fosse. Distanza legittima da voler colmare — esistono ottime ragioni intellettuali per sostenere che il DDD migliorerebbe certi codebase — ma allora va detta come tale, come progetto normativo, come proposta di cambiamento culturale. Non come denuncia di una regressione che non sta avvenendo, perché la posizione di partenza che Horvat dà per scontata ("prima si scriveva bene, ora l'AI ci fa scrivere male") non è mai esistita. Il codice che l'AI produce di default è il codice che la professione produce di default. Sempre.

---

## Appendice: sintesi dei commenti citati

I commenti al video citati in questo paper sono tutti pubblici e accessibili sotto il video originale di Zoran Horvat su YouTube. Sono riportati per illustrare che le obiezioni qui formulate non sono isolate ma rappresentano una posizione condivisa da una porzione significativa del pubblico tecnico.

- **@robertmrobo8954**: l'output dell'AI corrisponde all'input; l'audience del canale è composta da senior developer che non userebbero lo strumento come mostrato nel video.
- **@Sydra**: con un instructions file ben fatto, l'AI produce codice di alta qualità; è un moltiplicatore di produttività.
- **@latenerd2441 / @MixturaLife**: prompt scadenti producono output scadenti; servono buone pratiche per scrivere il prompt e valutare il risultato.
- **@adambickford8720**: lo stile OOP anemico (che lui chiama "procedural" in senso lato) funziona ed è accessibile a un'audience più ampia di quella che può lavorare su codebase DDD complesse.
- **@Mac_okee**: il modo corretto di usare l'AI è far precedere il codice da una fase di pianificazione.
- **@awmy-j6x**: la critica di Horvat è di pars destruens senza pars construens; non offre soluzioni concrete e contestuali.
- **@CourageToGroww**: il benchmark del "buon codice industriale" contro cui si misura l'AI è esso stesso problematico.
- **@gladiko2364**: il codice generato è migliore di quello prodotto da molti developer con anni di esperienza.
- **@supernova_eu_w**: il codice generato riflette il poco contesto fornito dall'utente; la responsabilità è dell'utente, non dello strumento.