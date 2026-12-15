# Dziennik weryfikacji — Notatnik (zadanie 3.4)

## 2026-12-08 — wpis wsteczny (budowa 2, uczciwie)

**Co zostało przyjęte bez sprawdzenia:**

- Sprawdzone: `dotnet build` przechodziło po zmianach (budowa się kompilowała).
- Sprawdzone: kod źródłowy wyglądał sensownie (format zapisu, `try/catch`, UTF-8).
- Nie sprawdzone: nie uruchomiłem aplikacji w GUI i nie wykonałem ręcznego testu „zapisz 5 notatek, zamknij, otwórz ponownie” — zaufałem, że logika w kodzie to robi.
- Nie sprawdzone: nie przetestowałem ręcznie scenariusza „plik `notatki.md` tylko do odczytu” w działającej aplikacji (sprawdziłem tylko, że jest `try/catch` w kodzie).
- Nie sprawdzone: nie sprawdziłem, czy notatka wieloliniowa z polskimi znakami przechodzi poprawnie przez zapis i ponowne wczytanie (round-trip) w uruchomionej aplikacji.
- Nie sprawdzone: nie zweryfikowałem w dokumentacji nazw/parametrów użytych w kodzie (np. `UTF8Encoding`, `DateTime.TryParseExact`, `AppContext.BaseDirectory`) — przyjąłem je, bo „wyglądały dobrze”.

## 2026-12-15 — sprawdzenie dzisiejsze (notatnik)

- Sprawdzone: `dotnet build -c Release` → kompilacja powiodła się, 0 ostrzeżeń, 0 błędów.
  Wynik: **OK**.
- Sprawdzone: uruchomienie `dotnet run --no-build -c Release` (start procesu aplikacji, 3 sekundy bez natychmiastowego crashu, potem zamknięty).
  Wynik: **OK** (aplikacja startuje).
- Sprawdzone: zapis zgodny z opisem notatnika — w kodzie `OnSaveClick` buduje wpis `## yyyy-MM-dd HH:mm — Tytuł` + treść, nowe notatki są wstawiane na początek (`_notes.Insert(0, note)`), całość jest zapisywana do jednego `notatki.md` przez `File.WriteAllText` z UTF-8 bez BOM; format odpowiada rundzie 4.
  Wynik: **OK** (zgodne z opisem/formatem).
- Nie wiadomo: czy przy realnym użyciu GUI nie ma problemu z fokusem/odświeżaniem listy na mojej maszynie (brak pełnego testu interakcyjnego klik-po-kliku).
- Nie wiadomo: jak aplikacja zachowa się przy bardzo dużym pliku `notatki.md` albo przy uszkodzonym formacie wpisu w pliku.

## Sprawdzona nazwa z kodu (której wcześniej nie umiałem wytłumaczyć)

- **Nazwa:** `encoderShouldEmitUTF8Identifier` (parametr konstruktora `new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)` w `MainWindow.axaml.cs`).
- **Gdzie sprawdziłem:** dokumentacja Microsoft Learn, `UTF8Encoding` constructors (`UTF8Encoding(Boolean)`).
- **Link:** https://learn.microsoft.com/en-us/dotnet/api/system.text.utf8encoding.-ctor?view=net-10.0#system-text-utf8encoding-ctor(system-boolean)
- **Data odczytania:** 2026-12-15.
- **Co to robi (jedno zdanie):** gdy parametr jest `true`, `GetPreamble()` zwraca znacznik BOM UTF-8; gdy `false`, preambuła jest pusta — w naszym zapisie ustawienie `false` oznacza brak BOM na początku pliku `notatki.md`.
- **Dodatkowa uwaga z dokumentacji:** samo ustawienie tego parametru nie powoduje automatycznego dopisania BOM przez `GetBytes`; to steruje preambułą (`GetPreamble()`).
