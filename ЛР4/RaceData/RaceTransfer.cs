using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using Microsoft.Data.Sqlite;

namespace RaceData;

public sealed class RaceTransfer
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic)
    };

    public Task<List<RaceResult>> LoadAsync(string sourcePath, bool slowMode,
        IProgress<WorkProgress> progress, CancellationToken token)
    {
        return Task.Run(() => ReadRowsAsync(sourcePath, slowMode, progress, token), token);
    }

    public Task<int> ExportAsync(string sourcePath, string targetPath, bool slowMode,
        IProgress<WorkProgress> progress, CancellationToken token)
    {
        return Task.Run(() => ExportCoreAsync(sourcePath, targetPath, slowMode, progress, token), token);
    }

    private static async Task<List<RaceResult>> ReadRowsAsync(string sourcePath, bool slowMode,
        IProgress<WorkProgress> progress, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        string fullPath = NormalizeSourcePath(sourcePath);
        if (!File.Exists(fullPath))
            throw new FileNotFoundException($"База не найдена: {fullPath}", fullPath);

        var settings = new SqliteConnectionStringBuilder
        {
            DataSource = fullPath,
            Mode = SqliteOpenMode.ReadOnly,
            Pooling = false
        };
        using var connection = new SqliteConnection(settings.ToString());
        connection.Open();

        // Обе команды читают один снимок данных.
        using var transaction = connection.BeginTransaction(deferred: true);
        using var countCommand = connection.CreateCommand();
        countCommand.Transaction = transaction;
        countCommand.CommandText = "SELECT COUNT(*) FROM RaceResults";
        int total = Convert.ToInt32(countCommand.ExecuteScalar());
        token.ThrowIfCancellationRequested();
        progress.Report(new WorkProgress(WorkProgress.Reading, 0, total));

        using var selectCommand = connection.CreateCommand();
        selectCommand.Transaction = transaction;
        selectCommand.CommandText = """
            SELECT Id, Driver, Car, Track, LapSeconds
            FROM RaceResults
            ORDER BY Id
            """;

        var rows = new List<RaceResult>();
        using var reader = selectCommand.ExecuteReader();
        while (reader.Read())
        {
            token.ThrowIfCancellationRequested();
            if (slowMode)
                await Task.Delay(50, token).ConfigureAwait(false);

            RaceResult row = ReadRow(reader);
            if (rows.Count > 0 && rows[^1].Id == row.Id)
                throw new InvalidDataException($"Id {row.Id} встречается несколько раз.");

            rows.Add(row);
            progress.Report(new WorkProgress(WorkProgress.Reading, rows.Count, total));
        }

        token.ThrowIfCancellationRequested();
        return rows;
    }

    private static string NormalizeSourcePath(string sourcePath)
    {
        if (string.IsNullOrWhiteSpace(sourcePath))
            throw new ArgumentException("Укажите путь к базе заездов.", nameof(sourcePath));

        return Path.GetFullPath(sourcePath);
    }

    private static RaceResult ReadRow(SqliteDataReader reader)
    {
        if (reader.IsDBNull(0) || reader.IsDBNull(1) || reader.IsDBNull(2)
            || reader.IsDBNull(3) || reader.IsDBNull(4))
            throw new InvalidDataException("В записи заезда есть пустое поле SQLite.");

        if (reader.GetFieldType(0) != typeof(long) || reader.GetFieldType(4) != typeof(long))
            throw new InvalidDataException("Id и время заезда должны быть целыми числами.");

        // SQLite хранит до 64 бит. Проверяем размер перед чтением времени в int.
        long seconds = reader.GetInt64(4);
        if (seconds < int.MinValue || seconds > int.MaxValue)
            throw new InvalidDataException("Значение времени заезда слишком велико.");

        var row = new RaceResult
        {
            Id = reader.GetInt64(0),
            Driver = reader.GetString(1),
            Car = reader.GetString(2),
            Track = reader.GetString(3),
            LapSeconds = reader.GetInt32(4)
        };
        RaceRules.Validate(row);
        return row;
    }

    private static async Task<int> ExportCoreAsync(string sourcePath, string targetPath, bool slowMode,
        IProgress<WorkProgress> progress, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        string source = NormalizeSourcePath(sourcePath);
        string target = Path.GetFullPath(targetPath);
        if (string.Equals(source, target, StringComparison.OrdinalIgnoreCase))
            throw new IOException("Исходную базу заменять нельзя. Выберите отдельный файл для копии.");
        if (Directory.Exists(target))
            throw new IOException("Для копии укажите имя файла, а не папку.");

        List<RaceResult> rows = await ReadRowsAsync(source, slowMode, progress, token)
            .ConfigureAwait(false);
        token.ThrowIfCancellationRequested();

        string folder = Path.GetDirectoryName(target) ?? throw new IOException("Укажите имя файла копии.");
        string temporary = Path.Combine(folder, $".race-export-{Path.GetRandomFileName()}.tmp");
        bool created = false;
        try
        {
            await using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write,
                FileShare.None, 4096, FileOptions.Asynchronous))
            {
                created = true;
                progress.Report(new WorkProgress(WorkProgress.Writing, 0, 0));
                await JsonSerializer.SerializeAsync(stream, rows, JsonOptions, token)
                    .ConfigureAwait(false);
                await stream.FlushAsync(token).ConfigureAwait(false);
            }

            token.ThrowIfCancellationRequested();
            File.Move(temporary, target, overwrite: true);
            created = false;
            return rows.Count;
        }
        finally
        {
            if (created)
            {
                // Ошибка уборки сохраняет исходную причину отказа.
                try { File.Delete(temporary); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }
    }
}
