namespace RaceLog;

/// <summary>
/// Одна запись журнала заездов. Модель описывает данные, а не элементы окна.
/// </summary>
public class RaceResult
{
    /// <summary>Ключ SQLite. При обычном добавлении назначается базой.</summary>
    public long Id { get; set; }

    /// <summary>Имя пилота после Trim, не пустое.</summary>
    public string Driver { get; set; } = "";

    /// <summary>Street, Sport или Prototype.</summary>
    public string Car { get; set; } = "";

    /// <summary>Учебный овал, Городское кольцо или Спринт.</summary>
    public string Track { get; set; } = "";

    /// <summary>Целые секунды от 30 до 600 включительно.</summary>
    public int LapSeconds { get; set; }
}
