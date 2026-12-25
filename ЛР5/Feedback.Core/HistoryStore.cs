using System.Text.Json;
namespace Feedback.Core;
public sealed class HistoryStore
{
    private readonly string path;
    public HistoryStore(string historyPath) => path = historyPath;
    public static void Validate(List<PredictionRecord>? rows)
    {
        if (rows is null) throw new InvalidDataException("В истории отсутствует список.");
        foreach (PredictionRecord? row in rows)
        {
            if (row is null || string.IsNullOrWhiteSpace(row.Text)
                || (row.Engine != "ONNX Runtime" && row.Engine != "ML.NET")
                || !float.IsFinite(row.PositiveProbability)
                || row.PositiveProbability < 0 || row.PositiveProbability > 1
                || !double.IsFinite(row.InferenceMilliseconds) || row.InferenceMilliseconds < 0
                || row.Label != (row.PositiveProbability >= 0.5f ? "Позитив" : "Негатив"))
                throw new InvalidDataException("В истории есть неверная запись.");
        }
    }
    public async Task<List<PredictionRecord>> LoadAsync(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (!File.Exists(path))
            return new List<PredictionRecord>();

        List<PredictionRecord>? rows = JsonSerializer.Deserialize<List<PredictionRecord>>(
            await File.ReadAllTextAsync(path, token));
        rows ??= new List<PredictionRecord>();
        Validate(rows);
        return rows;
    }

    public async Task SaveAsync(List<PredictionRecord> snapshot, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        Validate(snapshot);

        string folder = Path.GetDirectoryName(path)!;
        Directory.CreateDirectory(folder);
        string temporary = Path.Combine(folder, Path.GetRandomFileName());
        try
        {
            await using (FileStream stream = new FileStream(temporary, FileMode.CreateNew,
                FileAccess.Write, FileShare.None, 4096, FileOptions.Asynchronous))
            {
                await JsonSerializer.SerializeAsync(stream, snapshot,
                    cancellationToken: token);
                await stream.FlushAsync(token);
            }

            token.ThrowIfCancellationRequested();
            File.Move(temporary, path, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporary))
            {
                try { File.Delete(temporary); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }
    }
}
