using System.Text.Json;

namespace PilotNotes.Core;

/// <summary>
/// JSON-хранилище заметок. Путь передаётся через конструктор.
/// Ошибки передаются вызывающему коду и превращаются в текст
/// на уровне формы или ViewModel.
/// </summary>
public class JsonNoteStore : INoteStore
{
    private readonly string path;

    public JsonNoteStore(string path)
    {
        this.path = path;
    }

    /// <summary>
    /// Читает сохранённый список и проверяет его. Если сохранения ещё нет,
    /// возвращает новый пустой список.
    /// </summary>
    public List<Note> Load()
    {
        if (!File.Exists(path))
        {
            return new List<Note>();
        }

        string text = File.ReadAllText(path);
        List<Note>? copy = JsonSerializer.Deserialize<List<Note>>(text);
        return NoteRules.ValidateCopy(copy);
    }

    /// <summary>
    /// Сначала проверяет весь список, затем сериализует его
    /// с отступами для удобного чтения.
    /// </summary>
    public void Save(List<Note> notes)
    {
        List<Note> checkedCopy = NoteRules.ValidateCopy(notes);

        JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        string text = JsonSerializer.Serialize(checkedCopy, options);
        File.WriteAllText(path, text);
    }
}
