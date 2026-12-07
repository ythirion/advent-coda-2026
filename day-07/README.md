# Chapitre 7 - Disparition
On va devoir trouver le bug dans le système afin de comprendre pourquoi les dates dans les logs ne sont pas "logiques"...

> Qu'est-ce qui l'est encore avec l'Upside Down ?

## Etape 1 - Identifier le bug
Celui-ci est subtil mais lorqu'on appelle logout, 1 `argument` est passé à `now()` :

```java
public class Workshop {
    private final List<WorkshopEvent> events = new ArrayList<>();

    public void login(String elf) {
        events.add(new LoginEvent(now(), elf));
    }

    // Ici on passe c : c'est en fait l'heure au format UTC -> Clock.systemUTC();
    // Le bug est dépendant de la machine... LocalDateTime utilise l'heure système (UTC+x ici fonction du moment de l'année)
    // https://docs.oracle.com/en/java/javase/25/docs/api/java.base/java/time/LocalDateTime.html#now()
    public void logout(String elf) {
        events.add(new LogoutEvent(now(c), elf));
    }

    public void assemble(String elf, int quantity, String toy) {
        events.add(new AssemblyEvent(now(), elf, quantity, toy));
    }

    public void packageToys(String elf, int quantity, String toy) {
        events.add(new PackagingEvent(now(), elf, quantity, toy));
    }

    public void repair(String elf, String object) {
        events.add(new RepairEvent(now(), elf, object));
    }

    public List<WorkshopEvent> events() {
        return Collections.unmodifiableList(events);
    }
}
```

> Ce bug est sûrement apporté par ces fameuses interférences liées à l'Upside Down !!!

## Etape 2 - reproduire le bug
On va reproduire le bug présent dans le système à l'aide d'un [`Approval Test`](https://github.com/approvals/ApprovalTests.Java) :

```java
@Test
void timeline_should_be_in_correct_times_order() throws InterruptedException {
    workshop.login(LUMA);
    sleep(1000);
    workshop.repair(BRUM, "traîneau");
    workshop.login(TIKO);
    sleep(1000);
    workshop.assemble(TIKO, 1, "train");
    workshop.logout(TIKO);

    // Fais une comparaison de texte entre "received" et "verified" 
    Approvals.verify(
        // On crée une représentation textuelle des events
        String.join(System.lineSeparator(), workshop.events()
            .stream()
            .map(Object::toString)
            .toList()));
}
```

🔴 Au premier lancement, le test crée 2 fichiers : `WorkshopTest.timeline_should_be_in_correct_times_order.approved.txt` et `WorkshopTest.timeline_should_be_in_correct_times_order.received.txt` et échoue.

En effet, le principe d'`Approval` est de comparer le contenu de 2 fichiers.
Le fichier `**.verified.**` sert de source de vérité et il est vide ici:

![first-run.webp](img/first-run.webp)

Nous allons définir notre attente dans le fichier `verified`, en repartant des heures données dans les instructions des lutins, et adapter le code en conséquence. 

```text
[07:45:37] Luma s’est connecté
[07:45:38] Brum a réparé 1 traîneau
[07:45:38] Tiko s’est connecté
[07:45:39] Tiko a assemblé 1 train
[07:45:39] Tiko s’est déconnecté
```

## Etape 3 - corriger le bug
Nous allons devoir revoir la manière dont est utilisé le temps dans le système.
En effet, aujourd'hui le code des lutins contient ce qu'on appelle 1 `hard-wired dependency` (Exemple : `Singleton`, `static calls`) : `LocalDateTime.now()`.

Nous allons injecter 1 objet dont la responsabilité va être de manager le temps.
🔴 Celà nous permettra de le configurer (`UTC` par exemple) si besoin et de le substituer dans le cadre des tests :

```java
var workshop = new Workshop(
        new FakeTimer()
);
```

On crée le `FakeTimer` ainsi qu'une interface qu'on va pouvoir injecter au `Workshop` :
```java
@FunctionalInterface
public interface Timer {
    LocalDateTime now();
}
```

On adapte le `Workshop` :

```java
public class Workshop {
    private final List<WorkshopEvent> events = new ArrayList<>();
    private final Timer timer;

    // Injection du Timer : sécurisé des interférences de l'Upside Down
    public Workshop(Timer timer) {
        this.timer = timer;
    }

    public void login(String elf) {
        events.add(new LoginEvent(now(), elf));
    }
    
    ...

    // On utilise désormais la méthode now déclarée dans l'interface
    private LocalDateTime now() {
        return timer.now();
    }
}
```

On crée 1 `UtcTimer` pour le programme des lutins :
```java
public class UtcTimer implements Timer {
    @Override
    public LocalDateTime now() {
        return LocalDateTime.now(Clock.systemUTC());
    }
}
```

🟢 On adapte le `FakeTimer` afin de pouvoir configurer l'horaire :

```java
public class FakeTimer implements Timer {
    private final LocalDateTime startDateTime;
    private final long startNanoTime;

    public FakeTimer(LocalDateTime startDateTime) {
        this.startDateTime = startDateTime;
        this.startNanoTime = nanoTime();
    }

    @Override
    public LocalDateTime now() {
        long elapsedNanos = nanoTime() - startNanoTime;
        var elapsed = Duration.ofNanos(elapsedNanos);

        return startDateTime.plus(elapsed);
    }
}

// Le test ressemble maintenant à cela et passe :
@Test
void timeline_should_be_in_correct_times_order() throws InterruptedException {
    var workshop = new Workshop(
            new FakeTimer(
                    LocalDateTime.of(2026, 12, 7, 7, 45, 37)
            )
    );

    workshop.login(LUMA);
    sleep(1000);
    workshop.repair(BRUM, "traîneau");
    workshop.login(TIKO);
    sleep(1000);
    workshop.assemble(TIKO, 1, "train");
    workshop.logout(TIKO);

    Approvals.verify(eventsToStringFor(workshop));
}
```

Pour aller plus loin et se prémunir des interférences, nous pourrions utiliser 1 serveur de timestamping.
Pour en savoir plus, tu peux lire la [RFC 3161](https://www.rfc-editor.org/rfc/rfc3161).
