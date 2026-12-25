namespace RaceLog;

/// <summary>
/// Поиск и фильтр журнала. Возвращает новый список, не изменяя исходный.
/// </summary>
public static class RaceQuery
{
    /// <summary>
    /// Оставляет записи, имя пилота которых содержит текст запроса
    /// (без учёта регистра), и записи выбранной трассы.
    /// «Все трассы» не ограничивает журнал. Порядок по Id.
    /// </summary>
    public static List<RaceResult> Apply(List<RaceResult> all, string text, string track)
    {
        string query = (text ?? "").Trim();

        IEnumerable<RaceResult> rows = all;

        if (query.Length > 0)
        {
            rows = rows.Where(r => r.Driver.Contains(query, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrEmpty(track) && track != "Все трассы")
        {
            rows = rows.Where(r => r.Track == track);
        }

        return rows.OrderBy(r => r.Id).ToList();
    }
}
