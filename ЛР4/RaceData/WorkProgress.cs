namespace RaceData;

public sealed class WorkProgress
{
    public const string Reading = "Чтение";
    public const string Writing = "Запись копии";

    public WorkProgress(string stage, int done, int total)
    {
        Stage = stage;
        Done = done;
        Total = total;
    }

    public string Stage { get; }
    public int Done { get; }
    public int Total { get; }
    public int Percent => Total > 0 ? (int)(100L * Done / Total) : 0;
}
