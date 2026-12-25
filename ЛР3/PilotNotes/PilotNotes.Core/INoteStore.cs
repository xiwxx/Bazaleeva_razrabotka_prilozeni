namespace PilotNotes.Core;

/// <summary>
/// Договор хранилища заметок. Интерфейс задаёт операции,
/// а не способ их выполнения: реальное хранилище пишет в JSON,
/// проверочное может держать данные в памяти.
/// </summary>
public interface INoteStore
{
    List<Note> Load();

    void Save(List<Note> notes);
}
