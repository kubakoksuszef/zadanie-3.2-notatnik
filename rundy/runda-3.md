# Runda 3 — jeden przykład (one-shot)

## Prompt

```text
Zrób notatnik: pole na tytuł, pole na treść, przycisk zapisu i lista
zapisanych notatek. Notatki mają być zapisywane do pliku.

Notatki zapisuj do jednego pliku notatki.md w folderze projektu.
Polskie znaki mają zostać polskimi znakami. Najnowsza notatka na górze pliku.

Plik ma wyglądać dokładnie tak:

## 2026-09-08 14:32 — Zakupy
mleko
chleb

## 2026-09-07 09:15 — Pomysł na projekt
minutnik z historią sesji
```

## Co powstało na dysku

Powstał jeden plik `notatki.md` w folderze projektu.

### Plik: `notatki.md`

```md
## 2026-12-08 10:31 — Lista na jutro
Zabrać zeszyt
Naładować laptop

## 2026-12-08 10:30 — Zakupy
mleko
chleb
masło
```

## Obserwacje

- Format jest zgodny z przykładem: nagłówek `## data godzina — tytuł`, treść pod spodem, pusta linia między wpisami.
- Jeden przykład usunął większość niejasności z rundy 2 (wygląd nagłówka i odstępu).
- Przykład nie pokazywał jeszcze przypadku z myślnikiem w tytule ani bardzo długiej treści.
