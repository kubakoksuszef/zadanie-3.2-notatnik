# Zadanie 3.2 — Notatnik i cztery rundy próśb

Projekt z modułu 3 (Budowa 2: jak prosić, żeby dostać): prosty notatnik w Avalonia (.NET), budowany przez 5 rund promptowania (4 rundy z lekcji + meta-prompt) oraz ręczna poprawka `try/catch`.

## Co jest w repozytorium

- `Notatnik/` (kod w katalogu głównym repozytorium) — aplikacja Avalonia: tytuł, treść, przycisk zapisu, lista notatek.
- `rundy/` — kopie wyników z każdej rundy:
  - `runda-1.md` — sama prośba (bez formatu),
  - `runda-2.md` — prośba z dopisanym formatem,
  - `runda-2-powtorka.md` — ta sama prośba co runda 2, uruchomiona ponownie bez zmian,
  - `runda-3.md` — jeden przykład (one-shot),
  - `runda-4.md` — trzy przykłady (few-shot),
  - `runda-5.md` — prośba poprawiona przez model (meta-prompt).

## Jak uruchomić

```bash
dotnet run
```

Wymagany .NET SDK (projekt używa `net10.0` / Avalonia 12).

## Format zapisu (runda 4)

Notatki są zapisywane do jednego pliku `notatki.md` w folderze projektu (UTF-8, bez BOM). Najnowsza notatka jest na górze.

```md
## 2026-09-08 14:32 — Zakupy
mleko
chleb

## 2026-09-07 09:15 — Pomysł na projekt
minutnik z historią sesji
```

## Własną ręką: obsługa błędu

W `MainWindow.axaml.cs` zapis do pliku jest opakowany w `try/catch`. Gdy zapis się nie uda (np. plik `notatki.md` jest tylko do odczytu), aplikacja nie znika — w kontrolce `StatusText` pojawia się komunikat z powodem (`ex.Message`). Po zdjęciu atrybutu tylko do odczytu zapis działa ponownie.

## Powtórka rundy 2 (ten sam prompt, bez zmian)

Powtórzyłem rundę 2 bez zmiany promptu (`rundy/runda-2-powtorka.md`).

**Co się różniło:** w powtórce nie pojawiła się dodatkowa pusta linia na końcu pliku, która była w `runda-2.md`; reszta formatu (nagłówek, kolejność, polskie znaki) była taka sama. Różnica jest drobna, ale realna.

**Wniosek o rundach 1–4:** część różnic między rundami 1–4 mogła wynikać nie tylko z lepszego promptu, ale też z niedeterminizmu modelu — to samo zjawisko, które widać w powtórce rundy 2, tylko na mniejszą skalę; dlatego porównanie pojedynczych uruchomień nie jest pełnym pomiarem jakości promptu.

## Rada z dokumentacji promptowania (spoza lekcji)

**Źródło:** Anthropic, *Prompting best practices* — sekcja „Add context to improve performance”  
https://platform.claude.com/docs/en/build-with-claude/prompt-engineering/claude-prompting-best-practices  
Data odczytania: 2026-12-08.

**Rada (nie omawiana na lekcji):** podawać modelowi kontekst/motywację, czyli wyjaśnić *dlaczego* dana reguła jest ważna (np. „odpowiedź będzie czytana na głos, więc nie używaj wielokropków”), a nie tylko sam zakaz/regułę.

**Co to dało w notatniku:** dopisanie do promptu powodu „plik będzie otwierany w zwykłym edytorze tekstu i porównywany między rundami, dlatego format musi być dokładnie taki sam za każdym razem” zmniejszyło pokusę modelu do „ulepszania” formatu (np. dopisywania separatorów lub zmiany nagłówka) i ustabilizowało wynik rundy 4.

## Nazwa repozytorium (GitHub)

Sugerowana nazwa: `zadanie-3.2-notatnik` (spójna z poprzednim zadaniem `zadanie-3.1`).
