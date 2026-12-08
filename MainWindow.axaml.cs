using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Notatnik;

public partial class MainWindow : Window
{
    private readonly string _notesFilePath;
    private readonly List<NoteEntry> _notes = new();

    public MainWindow()
    {
        InitializeComponent();
        _notesFilePath = ResolveNotesFilePath();
        LoadNotes();
        RefreshNotesList();
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        string title = TitleBox.Text?.Trim() ?? string.Empty;
        string content = ContentBox.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(title) && string.IsNullOrWhiteSpace(content))
        {
            StatusText.Text = "Wpisz tytuł albo treść notatki.";
            return;
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            title = "Bez tytułu";
        }

        var note = new NoteEntry(
            CreatedAt: DateTime.Now,
            Title: title,
            Content: content
        );

        // Najnowsza notatka ma być na górze pliku i na górze listy.
        _notes.Insert(0, note);

        string fileContent = BuildFileContent(_notes);

        try
        {
            File.WriteAllText(_notesFilePath, fileContent, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            StatusText.Text = "Zapisano";
        }
        catch (Exception ex)
        {
            // Cofamy zmianę w pamięci, żeby lista nie kłamała względem pliku.
            _notes.RemoveAt(0);
            StatusText.Text = $"Nie udało się zapisać: {ex.Message}";
            RefreshNotesList();
            return;
        }

        TitleBox.Text = string.Empty;
        ContentBox.Text = string.Empty;
        RefreshNotesList();
    }

    private static string BuildFileContent(IReadOnlyList<NoteEntry> notes)
    {
        // Format rundy 4:
        // ## 2026-09-08 14:32 — Tytuł notatki
        // treść notatki
        //
        // (pusta linia między wpisami)
        var blocks = notes.Select(note =>
        {
            string header = $"## {note.CreatedAt:yyyy-MM-dd HH:mm} — {note.Title}";
            string body = note.Content ?? string.Empty;

            if (string.IsNullOrWhiteSpace(body))
            {
                return header;
            }

            return header + Environment.NewLine + body;
        });

        return string.Join(Environment.NewLine + Environment.NewLine, blocks) + Environment.NewLine;
    }

    private void LoadNotes()
    {
        _notes.Clear();

        if (!File.Exists(_notesFilePath))
        {
            return;
        }

        string text;
        try
        {
            text = File.ReadAllText(_notesFilePath, Encoding.UTF8);
        }
        catch
        {
            // Jeśli pliku nie da się odczytać, startujemy z pustą listą.
            StatusText.Text = "Nie udało się odczytać pliku notatki.md.";
            return;
        }

        _notes.AddRange(ParseNotes(text));
    }

    private static List<NoteEntry> ParseNotes(string text)
    {
        var result = new List<NoteEntry>();
        var normalized = text.Replace("\r\n", "\n").Replace("\r", "\n");
        var lines = normalized.Split('\n');

        DateTime? currentDate = null;
        string currentTitle = string.Empty;
        var bodyLines = new List<string>();

        void Flush()
        {
            if (currentDate == null)
            {
                return;
            }

            // Usuwamy jedną pustą linię na końcu treści, która pochodzi z separatora.
            while (bodyLines.Count > 0 && string.IsNullOrEmpty(bodyLines[^1]))
            {
                bodyLines.RemoveAt(bodyLines.Count - 1);
            }

            string body = string.Join(Environment.NewLine, bodyLines);
            result.Add(new NoteEntry(currentDate.Value, currentTitle, body));
        }

        foreach (string line in lines)
        {
            if (line.StartsWith("## ", StringComparison.Ordinal))
            {
                Flush();
                bodyLines.Clear();

                string header = line.Substring(3);
                int dashIndex = header.IndexOf(" — ", StringComparison.Ordinal);

                if (dashIndex > 0)
                {
                    string datePart = header.Substring(0, dashIndex).Trim();
                    string titlePart = header.Substring(dashIndex + 3).Trim();

                    if (DateTime.TryParseExact(
                            datePart,
                            "yyyy-MM-dd HH:mm",
                            System.Globalization.CultureInfo.InvariantCulture,
                            System.Globalization.DateTimeStyles.None,
                            out DateTime parsedDate))
                    {
                        currentDate = parsedDate;
                        currentTitle = string.IsNullOrWhiteSpace(titlePart) ? "Bez tytułu" : titlePart;
                    }
                    else
                    {
                        // Nieznany format nagłówka: traktujemy całość jako tytuł.
                        currentDate = DateTime.Now;
                        currentTitle = header.Trim();
                    }
                }
                else
                {
                    currentDate = DateTime.Now;
                    currentTitle = header.Trim();
                }

                continue;
            }

            if (currentDate != null)
            {
                bodyLines.Add(line);
            }
        }

        Flush();
        return result;
    }

    private void RefreshNotesList()
    {
        NotesList.ItemsSource = _notes
            .Select(note =>
            {
                string preview = note.Content.Replace(Environment.NewLine, " ");
                if (preview.Length > 60)
                {
                    preview = preview.Substring(0, 57) + "...";
                }

                string date = note.CreatedAt.ToString("yyyy-MM-dd HH:mm");
                if (string.IsNullOrWhiteSpace(preview))
                {
                    return $"{date} — {note.Title}";
                }

                return $"{date} — {note.Title}: {preview}";
            })
            .ToList();
    }

    private static string ResolveNotesFilePath()
    {
        // Preferujemy folder projektu (tam gdzie jest plik .csproj), żeby plik
        // notatki.md lądował w przewidywalnym miejscu przy `dotnet run`.
        string? dir = TryFindProjectDirectory(AppContext.BaseDirectory);
        dir ??= TryFindProjectDirectory(Environment.CurrentDirectory);
        dir ??= Environment.CurrentDirectory;

        return Path.Combine(dir, "notatki.md");
    }

    private static string? TryFindProjectDirectory(string start)
    {
        try
        {
            var current = new DirectoryInfo(start);
            for (int i = 0; i < 8 && current != null; i++)
            {
                bool hasCsproj = current.EnumerateFiles("*.csproj").Any();
                if (hasCsproj)
                {
                    return current.FullName;
                }

                current = current.Parent;
            }
        }
        catch
        {
            // Ignorujemy problemy z uprawnieniami/ścieżką i wracamy do fallbacku.
        }

        return null;
    }

    private sealed record NoteEntry(DateTime CreatedAt, string Title, string Content);
}
