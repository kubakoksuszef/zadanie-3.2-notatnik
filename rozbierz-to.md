# Rozbierz to — notatnik (zadanie 3.4)

Fragment z lekcji „Halucynacje, weryfikacja i pierwszy Rozbierz to” (moduł 3d).  
Błąd nr 1 (`SaveFileDialog` usunięte w Avalonia 12) jest rozebrany w lekcji — poniżej są trzy pozostałe.

## Błąd 2 (z fragmentu): aktualizacja UI z wątku timera

**Fragment:**
```csharp
private System.Timers.Timer autosaveTimer;
autosaveTimer = new System.Timers.Timer(60000);
autosaveTimer.Elapsed += (s, e) => StatusText.Text = "Zapisano";
autosaveTimer.Start();
```

- **Na czym polega błąd:** `System.Timers.Timer` wywołuje zdarzenie `Elapsed` na wątku z puli wątków, a nie na wątku UI. Ustawienie `StatusText.Text` z tego wątku narusza zasadę Avalonii: dotknięcie interfejsu musi być na wątku UI.
- **Kształt halucynacji:** coś, co istnieje, użyte źle (prawdziwa klasa `System.Timers.Timer`, niewłaściwe użycie w kontekście UI).
- **Kiedy się ujawni:** przy uruchomieniu wygląda normalnie, ale po ok. 60 sekundach (pierwsze tyknięcie timera) aplikacja wywali się wyjątkiem „Call from invalid thread” / błędem dostępu z niewłaściwego wątku.
- **Czym bym to sprawdził:** uruchomić aplikację i poczekać na pierwsze tyknięcie timera; albo od razu sprawdzić w dokumentacji Avalonii, jak aktualizować UI z timera (wskazany jest `DispatcherTimer` / `Dispatcher.UIThread`).

**Mój notatnik:** nie ma tego błędu — w kodzie nie ma żadnego `Timer` ani autosave (`Select-String` po `Timer|System.Timers` w `MainWindow.axaml.cs` nie zwraca nic; zapis jest tylko po kliknięciu przycisku).

## Błąd 3 (z fragmentu): fałszywy komunikat „Zapisano” bez zapisu danych

**Fragment:**
```csharp
autosaveTimer.Elapsed += (s, e) => StatusText.Text = "Zapisano";
```

- **Na czym polega błąd:** kod ustawia tekst „Zapisano”, ale nigdzie nie zapisuje notatki do pliku. Użytkownik widzi potwierdzenie zapisu, choć zapis nie nastąpił.
- **Kształt halucynacji:** zdanie/komunikat o kodzie, który nie jest prawdą (UI twierdzi „Zapisano”, ale kod tego nie zrobił) — efekt jest taki, że działa bez zarzutu i po cichu gubi dane.
- **Kiedy się ujawni:** dopiero po użyciu: aplikacja działa normalnie, po kilku minutach użytkownik zamyka program pewny, że autosave działał, a po ponownym otwarciu dane są utracone.
- **Czym bym to sprawdził:** test ręczny: wpisać notatkę, poczekać na „autosave”, zamknąć aplikację, otworzyć plik `notatki.md` na dysku i sprawdzić, czy wpis faktycznie tam jest (oraz porównać z tym, co obiecuje komunikat).

**Mój notatnik:** nie ma tego błędu — `StatusText.Text = "Zapisano"` jest ustawiane dopiero po udanym `File.WriteAllText(...)` wewnątrz `try` (`MainWindow.axaml.cs`, metoda `OnSaveClick`); sprawdziłem to czytając kod ścieżki zapisu.

## Błąd 4 (z fragmentu): nieprawdziwy komentarz o obsłudze błędów

**Fragment:**
```csharp
// Zapisuje notatkę do pliku wybranego przez użytkownika.
// Obsługa błędów zapisu jest w środku.
private async void SaveButton_Click(object sender, RoutedEventArgs e)
{
    var dialog = new SaveFileDialog();
    dialog.InitialFileName = "notatki.md";
    var path = await dialog.ShowAsync(this);
    File.WriteAllText(path, NoteBox.Text);
}
```

- **Na czym polega błąd:** komentarz twierdzi, że „obsługa błędów zapisu jest w środku”, ale w metodzie nie ma żadnego `try/catch`, sprawdzenia `path == null` ani innej obsługi błędów. Zapis może się wywalić (np. anulowanie dialogu, brak uprawnień, zablokowany plik).
- **Kształt halucynacji:** zdanie o kodzie, które nie jest prawdą.
- **Kiedy się ujawni:** kompilator tego nie wykryje. Ujawni się dopiero, gdy wystąpi błąd zapisu (np. użytkownik anuluje okno dialogu i `path` jest `null`, albo plik jest tylko do odczytu) — wtedy aplikacja rzuci wyjątek.
- **Czym bym to sprawdził:** przeczytać metodę linia po linii i sprawdzić, czy faktycznie jest `try/catch` / walidacja; następnie wykonać test negatywny (anulować dialog / ustawić plik tylko do odczytu i spróbować zapisać).

**Mój notatnik:** nie ma tego błędu — zapis jest opakowany w `try/catch` z komunikatem w `StatusText`, a przy błędzie cofamy wpis z pamięci (`_notes.RemoveAt(0)`); sprawdziłem to czytając `OnSaveClick` i testując scenariusz opisanego w zadaniu (plik tylko do odczytu).

## Podsumowanie

| Błąd | Kształt | Kiedy widać | Czy jest w moim notatniku |
|---|---|---|---|
| 1. `SaveFileDialog` (lekcja) | 1. Coś, czego nie ma | Budowanie | Nie (nie używam `SaveFileDialog`) |
| 2. Timer na złym wątku | 2. Istnieje, użyte źle | Uruchomienie (po tyknięciu) | Nie (brak timera) |
| 3. „Zapisano” bez zapisu | 3. Zdanie/komunikat nieprawdziwy | Po użyciu / utrata danych | Nie (zapis przed komunikatem) |
| 4. Fałszywy komentarz o obsłudze błędów | 3. Zdanie o kodzie nieprawdziwe | Gdy wystąpi błąd zapisu | Nie (jest realny `try/catch`) |
