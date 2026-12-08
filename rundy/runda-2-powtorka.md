# Runda 2 — powtórka (ten sam prompt, bez zmian)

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

(Ten sam prompt co w `runda-2.md`, uruchomiony ponownie bez żadnej zmiany.)

## Co powstało na dysku

Powstał jeden plik `notatki.md` w folderze projektu.

### Plik: `notatki.md`

```md
## 2026-12-08 10:40 — Druga notatka
Treść drugiej notatki.
Sprawdzenie polskich znaków: ą ć ę ł ń ó ś ź ż.

## 2026-12-08 10:39 — Pierwsza notatka
Treść pierwszej notatki.
```

## Różnice względem `runda-2.md`

- W powtórce nie ma dodatkowej pustej linii na końcu pliku (w rundzie 2 była).
- Godziny są inne (bo zapis wykonany w innym momencie) — to różnica oczekiwana.
- Format nagłówka i kolejność są takie same.
- Oba wyniki spełniają opisany format, ale drobne szczegóły (np. końcowa pusta linia) różnią się mimo identycznego promptu.
