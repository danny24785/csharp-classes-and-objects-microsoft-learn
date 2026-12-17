# C#-klassen en -objecten

Een klein consolevoorbeeld om te oefenen met klassen en objecten in C#.

## Uitvoeren

Installeer de [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) en voer in de hoofdmap van de repository uit:

```sh
dotnet run --project ClassesAndObjects.csproj
```

## Wat laat het voorbeeld zien?

- `Person` is een **klasse**: een blauwdruk voor objecten.
- De constructor `Person(string name)` geeft elk nieuw object een naam.
- Met `new Person(...)` worden twee afzonderlijke **objecten** gemaakt.
- `Name` is een **property** en `Greet()` is een **methode**.
- Het wijzigen van de naam van het eerste object verandert de naam van het tweede object niet.
- `BankAccount` laat stortingen, opnames en transactiegeschiedenis zien.

Lees meer in de [Microsoft Learn-documentatie over objectgeoriënteerd programmeren in C#](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/object-oriented/).
