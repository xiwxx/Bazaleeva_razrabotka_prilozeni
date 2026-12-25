namespace PilotNotes.Core;

/// <summary>
/// Общие правила заметок. Не знают об элементах управления
/// и работают одинаково во всех трёх приложениях.
/// </summary>
public static class NoteRules
{
    /// <summary>
    /// Удаляет пробелы по краям. Для пустого текста выбрасывает
    /// ArgumentException с просьбой ввести заметку.
    /// </summary>
    public static string CleanText(string? text)
    {
        string clean = (text ?? "").Trim();
        if (clean.Length == 0)
        {
            throw new ArgumentException("Введите текст заметки.");
        }
        return clean;
    }

    /// <summary>
    /// Наибольший Id плюс единица. Для пустого списка — 1.
    /// Не использует номер выбранной строки.
    /// </summary>
    public static long NextId(List<Note> notes)
    {
        long max = 0;
        foreach (Note note in notes)
        {
            if (note.Id > max)
            {
                max = note.Id;
            }
        }
        return max + 1;
    }

    /// <summary>
    /// Поиск буквальной подстроки без учёта регистра.
    /// Пустой запрос возвращает копию всех заметок. Исходный список не меняется.
    /// </summary>
    public static List<Note> Find(List<Note> notes, string? query)
    {
        string text = (query ?? "").Trim();
        if (text.Length == 0)
        {
            return new List<Note>(notes);
        }
        return notes
            .Where(n => n.Text.Contains(text, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    /// <summary>
    /// Проверяет целую копию журнала: положительные Id без повторов
    /// и непустой текст. Пустой список разрешён. Неверная заметка
    /// отклоняет всю копию. Возвращает отдельный проверенный список.
    /// </summary>
    public static List<Note> ValidateCopy(List<Note>? copy)
    {
        if (copy is null)
        {
            throw new ArgumentException("Копия не прочитана.");
        }

        List<long> seenIds = new List<long>();
        foreach (Note note in copy)
        {
            if (note.Id <= 0)
            {
                throw new ArgumentException("Id должен быть положительным: " + note.Id);
            }
            if (seenIds.Contains(note.Id))
            {
                throw new ArgumentException("Повтор Id в копии: " + note.Id);
            }
            if (string.IsNullOrWhiteSpace(note.Text))
            {
                throw new ArgumentException("Пустой текст у заметки Id " + note.Id + ".");
            }
            seenIds.Add(note.Id);
        }

        return new List<Note>(copy);
    }
}
