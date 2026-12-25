namespace PilotNotes.Core;

/// <summary>
/// Одна заметка о тренировочном заезде. Модель описывает данные,
/// а не элементы управления.
/// </summary>
public class Note
{
    /// <summary>Отличает одну заметку от другой. Убирается только вместе с заметкой.</summary>
    public long Id { get; set; }

    /// <summary>Текст заметки. Пустое начальное значение не разрешает сохранить пустую заметку.</summary>
    public string Text { get; set; } = "";
}
