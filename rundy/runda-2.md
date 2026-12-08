# Runda 2 — prośba z formatem

## Prompt

```text
Zrób notatnik: pole na tytuł, pole na treść, przycisk zapisu i lista
zapisanych notatek. Notatki mają być zapisywane do pliku.

Notatki zapisuj do jednego pliku notatki.md w folderze projektu.
Format wpisu:

## 2026-09-08 14:32 — Tytuł notatki
treść notatki, może mieć kilka linii

Między wpisami pusta linia. Najnowsza notatka na górze pliku.
Polskie znaki mają zostać polskimi znakami.
```

## Co powstało na dysku

Powstał jeden plik `notatki.md` w folderze projektu.

### Plik: `notatki.md`

```md
## 2026-12-08 10:22 — Druga notatka
Treść drugiej notatki.
Sprawdzenie polskich znaków: ą ć ę ł ń ó ś ź ż.

## 2026-12-08 10:21 — Pierwsza notatka
Treść pierwszej notatki.

```

## Obserwacje

- Jest jeden plik `notatki.md` — zgodnie z prośbą.
- Format nagłówka jest zgodny (data, godzina, myślnik, tytuł).
- Najnowsza notatka jest na górze.
- Polskie znaki zostały zachowane.
- Jest drobna niepewność: pusta linia na końcu pliku pojawia się czasem inaczej przy kolejnych zapisach (widać jedną dodatkową linię).
- Format jest już przewidywalny, bo został opisany wprost.
