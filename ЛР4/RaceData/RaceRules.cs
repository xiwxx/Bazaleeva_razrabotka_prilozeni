namespace RaceData;

public static class RaceRules
{
    public const int MinLapSeconds = 30;
    public const int MaxLapSeconds = 600;
    public const string AllTracks = "Все трассы";

    public static IReadOnlyList<string> Cars { get; } =
        Array.AsReadOnly(new[] { "Street", "Sport", "Prototype" });

    public static IReadOnlyList<string> Tracks { get; } =
        Array.AsReadOnly(new[] { "Учебный овал", "Городское кольцо", "Спринт" });

    public static void Validate(RaceResult row)
    {
        if (row.Id <= 0)
            throw new InvalidDataException("Id заезда должен быть положительным.");
        if (string.IsNullOrWhiteSpace(row.Driver))
            throw new InvalidDataException($"Заезд {row.Id}: имя пилота отсутствует.");
        if (!Cars.Contains(row.Car))
            throw new InvalidDataException($"Заезд {row.Id}: неизвестный автомобиль.");
        if (!Tracks.Contains(row.Track))
            throw new InvalidDataException($"Заезд {row.Id}: неизвестная трасса.");
        if (row.LapSeconds < MinLapSeconds || row.LapSeconds > MaxLapSeconds)
            throw new InvalidDataException(
                $"Заезд {row.Id}: время должно быть от {MinLapSeconds} до {MaxLapSeconds} секунд.");
    }
}
