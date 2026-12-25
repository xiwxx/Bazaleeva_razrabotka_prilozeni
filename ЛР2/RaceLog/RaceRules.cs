namespace RaceLog;

/// <summary>
/// Общие правила журнала: границы времени, варианты выбора и проверки записи.
/// Правила нужны и форме, и восстановлению копии, поэтому вынесены отдельно.
/// </summary>
public static class RaceRules
{
    // Учебный круг: от половины минуты до десяти минут.
    public const int MinLapSeconds = 30;
    public const int MaxLapSeconds = 600;

    public static readonly string[] Cars = { "Street", "Sport", "Prototype" };

    public static readonly string[] Tracks = { "Учебный овал", "Городское кольцо", "Спринт" };

    /// <summary>
    /// Проверяет одну запись. При нарушении выбрасывает ArgumentException
    /// с конкретным текстом причины.
    /// </summary>
    public static void Validate(RaceResult? row)
    {
        if (row is null)
        {
            throw new ArgumentException("Пустая запись.");
        }

        if (string.IsNullOrWhiteSpace(row.Driver))
        {
            throw new ArgumentException("Введите имя пилота.");
        }

        if (!Cars.Contains(row.Car))
        {
            throw new ArgumentException("Неизвестный автомобиль: " + row.Car);
        }

        if (!Tracks.Contains(row.Track))
        {
            throw new ArgumentException("Неизвестная трасса: " + row.Track);
        }

        if (row.LapSeconds < MinLapSeconds || row.LapSeconds > MaxLapSeconds)
        {
            throw new ArgumentException(
                $"Время должно быть от {MinLapSeconds} до {MaxLapSeconds} с.");
        }
    }

    /// <summary>
    /// Проверяет целую копию журнала: каждую запись, положительность Id
    /// и отсутствие повторов. Неверная запись отклоняет весь импорт.
    /// Корректный пустой список разрешён.
    /// </summary>
    public static void ValidateImport(List<RaceResult>? rows)
    {
        if (rows is null)
        {
            throw new ArgumentException("Копия не прочитана.");
        }

        List<long> seenIds = new List<long>();
        foreach (RaceResult row in rows)
        {
            Validate(row);

            if (row.Id <= 0)
            {
                throw new ArgumentException("Id должен быть положительным: " + row.Id);
            }

            if (seenIds.Contains(row.Id))
            {
                throw new ArgumentException("Повтор Id в копии: " + row.Id);
            }
            seenIds.Add(row.Id);
        }
    }
}
