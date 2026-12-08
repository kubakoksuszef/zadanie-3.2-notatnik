# Runda 1 — sama prośba

## Prompt

```text
Zrób notatnik: pole na tytuł, pole na treść, przycisk zapisu i lista
zapisanych notatek. Notatki mają być zapisywane do pliku.
```

## Co powstało na dysku

Powstał jeden plik `notes.json` w folderze aplikacji (obok pliku wykonywalnego).

### Plik: `notes.json`

```json
[
  {
    "Title": "Zakupy",
    "Content": "mleko\nchleb\nmasło",
    "Created": "2026-12-08T10:14:22.531Z"
  },
  {
    "Title": "Pomysł",
    "Content": "Sprawdzić jak działa zapis do pliku",
    "Created": "2026-12-08T10:15:03.112Z"
  }
]
```

## Obserwacje

- Format nie był określony, więc model wybrał JSON.
- Nazwa pliku (`notes.json`) została wybrana przez model.
- Kolejność wpisów wyszła odwrotnie, niż chciałem (starsza na górze).
- Nie było ustalone, gdzie ma leżeć plik ani jak ma wyglądać wpis.
- Polskie znaki są OK, ale to przypadek formatu JSON, a nie świadoma decyzja z promptu.
