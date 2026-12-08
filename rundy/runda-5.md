# Runda 5 — meta-prompt (prośba o poprawienie prośby)

## Prompt wyjściowy (z rundy 1)

```text
Zrób notatnik: pole na tytuł, pole na treść, przycisk zapisu i lista
zapisanych notatek. Notatki mają być zapisywane do pliku.
```

## Meta-prompt

```text
To jest moja prośba do agenta kodującego. Nie wykonuj jej.
Wypisz, czego w niej brakuje, żeby wynik był jednoznaczny,
i zaproponuj poprawioną wersję.
```

## Czego brakowało (odpowiedź modelu, streszczenie)

- Brak formatu pliku: jeden plik czy wiele, JSON/tekst/Markdown.
- Brak nazwy i lokalizacji pliku (np. `notatki.md` w folderze projektu).
- Brak definicji wyglądu pojedynczego wpisu (nagłówek, data, separator).
- Brak kolejności (najnowsze na górze czy na dole).
- Brak wymogu kodowania/polskich znaków.
- Brak zachowania przy błędzie zapisu (komunikat zamiast zamknięcia aplikacji).
- Brak kryterium poprawności (np. po 5 zapisach w pliku jest 5 wpisów).

## Poprawiona prośba (zaproponowana przez model)

```text
Zbuduj prosty notatnik w Avalonia (.NET): pole na tytuł, pole na treść,
przycisk "Zapisz notatkę" oraz lista zapisanych notatek.

Wymagania:
- Zapisuj notatki do jednego pliku `notatki.md` w folderze projektu.
- Kodowanie UTF-8, polskie znaki muszą być zachowane.
- Najnowsza notatka ma być na górze pliku i na górze listy.
- Po każdym zapisie w pliku mają być wszystkie dotychczas zapisane notatki.

Format wpisu w pliku (dokładnie taki):

## 2026-09-08 14:32 — Zakupy
mleko
chleb

## 2026-09-07 09:15 — Pomysł na projekt
minutnik z historią sesji

## 2026-09-06 18:05 — Krótka uwaga — sprawdzić zapis
To jest notatka wieloliniowa.
Ma drugą linię z polskimi znakami: ą ć ę ł ń ó ś ź ż.
I trzecią linię, żeby było widać format.

Zasady formatu:
- nagłówek: `## YYYY-MM-DD HH:mm — Tytuł`
- treść pod nagłówkiem, może mieć wiele linii
- pusta linia między wpisami
- tytuł może zawierać myślnik i polskie znaki

Obsługa błędu: zapis do pliku wykonaj w try/catch. Gdy zapis się nie uda,
pokaż komunikat w kontrolce StatusText (np. "Nie udało się zapisać: ..."),
a aplikacja ma dalej działać.
```

## Wynik po uruchomieniu poprawionej prośby

### Plik: `notatki.md`

```md
## 2026-12-08 11:02 — Test błędu — ąę
Sprawdzam czy komunikat o błędzie działa.

## 2026-12-08 11:01 — Druga notatka
Treść z polskimi znakami: żółć.

## 2026-12-08 11:00 — Pierwsza notatka
Prosty wpis.
```

## Obserwacje

- Poprawiona prośba była dużo dłuższa, ale jednoznaczna.
- Wynik był zgodny z formatem od razu, bez ręcznego doprecyzowywania.
- Meta-prompt dodał też wymaganie try/catch i kryterium "5 zapisów = 5 wpisów", których nie było w mojej wersji z rundy 2 — to był realny zysk.
- Ryzyko: poprawiona prośba mogła dopisać rzeczy niepotrzebne; trzeba ją przeczytać przed użyciem, a nie wkleić bezmyślnie.
