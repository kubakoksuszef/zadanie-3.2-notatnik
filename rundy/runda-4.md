# Runda 4 — trzy przykłady (few-shot)

## Prompt

```text
Zrób notatnik: pole na tytuł, pole na treść, przycisk zapisu i lista
zapisanych notatek. Notatki mają być zapisywane do pliku.

Notatki zapisuj do jednego pliku notatki.md w folderze projektu.
Polskie znaki mają zostać polskimi znakami. Najnowsza notatka na górze pliku.
Między wpisami pusta linia.

Plik ma wyglądać dokładnie tak:

## 2026-09-08 14:32 — Zakupy
mleko
chleb

## 2026-09-07 09:15 — Pomysł na projekt
minutnik z historią sesji

## 2026-09-06 18:05 — Krótka uwaga — sprawdzić zapis
To jest notatka wieloliniowa.
Ma drugą linię z polskimi znakami: ą ć ę ł ń ó ś ź ż.
I trzecią linię, żeby było widać format.
```

## Co powstało na dysku

Powstał jeden plik `notatki.md` w folderze projektu.

### Plik: `notatki.md`

```md
## 2026-12-08 10:45 — Krótka uwaga — sprawdzić ąę
To jest test po rundzie 4.
Druga linia z polskimi znakami: ą ć ę ł ń ó ś ź ż.

## 2026-12-08 10:44 — Zakupy
mleko
chleb

## 2026-12-08 10:43 — Pomysł
minutnik z historią sesji
```

## Obserwacje

- Trzy przykłady (jednolinijkowy, wielolinijkowy, z polskimi znakami i myślnikiem w tytule) usunęły ostatnie niejasności formatu.
- Wynik jest dokładnie w oczekiwanym kształcie.
- To pokazuje, że kosztowało to kilka krótkich przykładów, a nie "mądrzejszą" prośbę.
