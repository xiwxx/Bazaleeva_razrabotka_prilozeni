using System.Text;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using RaceData;

Console.OutputEncoding = Encoding.UTF8;

string data = Path.Combine(AppContext.BaseDirectory, "Данные");
string large = Path.Combine(data, "Заезды.db");
string small = Path.Combine(data, "Шесть заездов.db");
string empty = Path.Combine(data, "Пустой журнал.db");
string damaged = Path.Combine(data, "Нечитаемая база.db");
string scratch = Directory.CreateTempSubdirectory("RaceLog-Checks-").FullName;
var transfer = new RaceTransfer();
var noProgress = new InlineProgress(_ => { });
int passed = 0;
int failed = 0;

try
{
    await Check("Большой журнал содержит 120 заездов", async () =>
    {
        Require((await Load(large)).Count == 120, "Ожидалось 120 записей.");
    });

    await Check("Заезды отсортированы по Id от 1 до 120", async () =>
    {
        var rows = await Load(large);
        Require(rows.Select(row => row.Id).SequenceEqual(Enumerable.Range(1, 120).Select(id => (long)id)),
            "Последовательность Id отличается от ожидаемой.");
    });

    await Check("Малый журнал содержит шесть заездов", async () =>
    {
        Require((await Load(small)).Count == 6, "Ожидалось 6 записей.");
    });

    await Check("Данные шести заездов совпадают с методичкой", async () =>
    {
        var expected = new (long, string, string, string, int)[]
        {
            (1, "Анна", "Street", "Учебный овал", 94),
            (2, "Борис", "Sport", "Городское кольцо", 126),
            (3, "Анна", "Prototype", "Спринт", 73),
            (4, "Вера", "Street", "Учебный овал", 101),
            (5, "Глеб", "Sport", "Спринт", 80),
            (6, "Дина", "Prototype", "Городское кольцо", 118),
        };
        Require((await Load(small)).Select(Fields).SequenceEqual(expected), "Данные заездов отличаются.");
    });

    await Check("В большом журнале по 40 заездов на каждой трассе", async () =>
    {
        var byTrack = (await Load(large)).GroupBy(row => row.Track).ToDictionary(group => group.Key, group => group.Count());
        foreach (string track in new[] { "Учебный овал", "Городское кольцо", "Спринт" })
            Require(byTrack.TryGetValue(track, out int count) && count == 40, $"Неверное количество для трассы «{track}».");
        Require(byTrack.Count == 3, "Ожидались три трассы.");
    });

    await Check("Пустой журнал возвращает пустой список и сообщает 0 из 0", async () =>
    {
        var messages = new List<WorkProgress>();
        Require((await Load(empty, new InlineProgress(messages.Add))).Count == 0, "Ожидался пустой список.");
        Require(messages.Count == 1 && messages[0] is { Stage: WorkProgress.Reading, Done: 0, Total: 0, Percent: 0 },
            "Ожидалось одно сообщение о чтении пустого журнала.");
    });

    await Check("Пустой путь отклоняется, отсутствующий источник не создаётся", async () =>
    {
        string target = Path.Combine(scratch, "blank.json");
        await Expect<ArgumentException>(() => Load(" "));
        await Expect<ArgumentException>(() => Export(" ", target));
        Require(!File.Exists(target), "Пустой исходный путь привёл к созданию копии.");

        string missing = Path.Combine(scratch, "missing.db");
        await Expect<FileNotFoundException>(() => Load(missing));
        Require(!File.Exists(missing), "Создан новый файл базы.");
    });

    await Check("Нечитаемая база отклоняется", async () =>
    {
        await Expect<SqliteException>(() => Load(damaged));
    });

    await Check("Чтение принимает токен, отменённый до запуска", async () =>
    {
        using var run = new CancellationTokenSource();
        run.Cancel();
        await Expect<OperationCanceledException>(() => Load(large, token: run.Token));
    });

    await Check("Чтение останавливается после запроса отмены на пятой записи", async () =>
    {
        using var run = new CancellationTokenSource();
        int last = 0;
        var progress = new InlineProgress(p =>
        {
            last = p.Done;
            if (p.Done == 5)
                run.Cancel();
        });
        await Expect<OperationCanceledException>(() => Load(large, progress, run.Token, slow: true));
        Require(last == 5, $"Номер последней обработанной записи: {last}, ожидался 5.");
    });

    await Check("После отмены можно снова прочитать журнал с новым токеном", async () =>
    {
        using var first = new CancellationTokenSource();
        using var retry = new CancellationTokenSource();
        first.Cancel();
        await Expect<OperationCanceledException>(() => Load(small, token: first.Token));
        Require((await Load(small, token: retry.Token)).Count == 6, "Повторное чтение не вернуло шесть заездов.");
    });

    await Check("Прогресс чтения последовательно показывает 0–120 из 120", async () =>
    {
        var messages = new List<WorkProgress>();
        await Load(large, new InlineProgress(messages.Add));
        Require(messages.Select(p => p.Done).SequenceEqual(Enumerable.Range(0, 121)), "Неверная последовательность прогресса.");
        Require(messages.All(p => p.Total == 120 && p.Stage == WorkProgress.Reading), "Неверная стадия или общее количество.");
    });

    await Check("Процент вычисляется корректно, включая неизвестный объём", () =>
    {
        Require(new WorkProgress(WorkProgress.Reading, 1, 3).Percent == 33, "Ожидалось округление до 33%.");
        Require(new WorkProgress(WorkProgress.Reading, 120, 120).Percent == 100, "Ожидалось 100%.");
        Require(new WorkProgress(WorkProgress.Writing, 0, 0).Percent == 0, "При Total = 0 ожидается 0%.");
        return Task.CompletedTask;
    });

    await Check("Граничные значения 30 и 600 секунд допускаются", async () =>
    {
        string path = CreateJournal("bounds.db", (1, "Анна", "Street", "Спринт", 30), (2, "Анна", "Street", "Спринт", 600));
        Require((await Load(path)).Select(row => row.LapSeconds).SequenceEqual(new[] { 30, 600 }), "Границы диапазона потеряны.");
    });

    await Check("Значения 29 и 601 секунда отклоняются", async () =>
    {
        foreach (int seconds in new[] { 29, 601 })
        {
            string path = CreateJournal($"lap-{seconds}.db", (1, "Анна", "Street", "Спринт", seconds));
            await Expect<InvalidDataException>(() => Load(path));
        }
    });

    await Check("Некорректный Id, пилот, автомобиль или трасса отклоняются", async () =>
    {
        var invalidRows = new (long, string, string, string, int)[]
        {
            (0, "Анна", "Street", "Спринт", 73),
            (1, " ", "Street", "Спринт", 73),
            (1, "Анна", "Неизвестный автомобиль", "Спринт", 73),
            (1, "Анна", "Street", "Неизвестная трасса", 73),
        };
        for (int i = 0; i < invalidRows.Length; i++)
        {
            string path = CreateJournal($"row-{i}.db", invalidRows[i]);
            await Expect<InvalidDataException>(() => Load(path));
        }
    });

    await Check("Экспорт большого журнала сохраняет все поля 120 записей", async () =>
    {
        string target = Path.Combine(scratch, "all.json");
        byte[] sourceBefore = File.ReadAllBytes(large);
        var expected = (await Load(large)).Select(Fields);
        Require(await Export(large, target) == 120, "Экспорт вернул неверное количество.");
        Require((await ReadCopy(target)).Select(Fields).SequenceEqual(expected), "Поля в копии отличаются от SQLite.");
        Require(File.ReadAllBytes(large).SequenceEqual(sourceBefore), "Файл SQLite был изменён.");
    });

    await Check("Экспорт использует выбранный источник после чтения другой базы", async () =>
    {
        string target = Path.Combine(scratch, "chosen.json");
        await Load(large);
        Require(await Export(small, target) == 6, "Ожидался экспорт шести заездов из выбранного источника.");
        Require((await ReadCopy(target)).Count == 6, "Копия содержит неверное количество.");
    });

    await Check("Пустой журнал экспортируется в JSON-массив []", async () =>
    {
        string target = Path.Combine(scratch, "empty.json");
        Require(await Export(empty, target) == 0, "Ожидалось ноль записей.");
        using var json = JsonDocument.Parse(await File.ReadAllTextAsync(target));
        Require(json.RootElement.GetArrayLength() == 0, "Ожидался пустой массив.");
    });

    await Check("Экспорт сообщает о чтении и о записи с неизвестным объёмом", async () =>
    {
        string target = Path.Combine(scratch, "progress.json");
        var messages = new List<WorkProgress>();
        await Export(small, target, new InlineProgress(messages.Add));
        Require(messages.Count == 8, "Ожидались начальный прогресс, шесть сообщений чтения и одно сообщение записи.");
        var reading = messages.Take(7).ToList();
        Require(reading.Select(p => p.Done).SequenceEqual(Enumerable.Range(0, 7))
            && reading.All(p => p.Stage == WorkProgress.Reading && p.Total == 6), "Неверный прогресс чтения.");
        Require(messages[^1] is { Stage: WorkProgress.Writing, Done: 0, Total: 0 }, "Неверная стадия записи.");
    });

    await Check("Полный путь не позволяет экспортировать поверх выбранной базы", async () =>
    {
        string copy = Path.Combine(scratch, "protected.db");
        File.Copy(small, copy);
        byte[] sourceBefore = File.ReadAllBytes(copy);
        await Expect<IOException>(() => Export(copy, Path.Combine(scratch, ".", "PROTECTED.db")));
        Require((await Load(copy)).Count == 6, "База перестала читаться.");
        Require(File.ReadAllBytes(copy).SequenceEqual(sourceBefore), "Исходная база изменилась.");
    });

    await Check("Назначение в отсутствующей папке отклоняется", async () =>
    {
        string target = Path.Combine(scratch, "absent", "races.json");
        await Expect<IOException>(() => Export(small, target));
        Require(!File.Exists(target), "Несмотря на отказ появилась копия.");
    });

    await Check("Каталог нельзя заменить готовой копией", async () =>
    {
        string folder = Directory.CreateDirectory(Path.Combine(scratch, "folder-target")).FullName;
        await Expect<IOException>(() => Export(small, folder));
        Require(Directory.Exists(folder), "Каталог исчез после отказа.");
    });

    await Check("Отмена во время чтения для экспорта сохраняет прежнюю копию", async () =>
    {
        string target = Path.Combine(scratch, "cancel-reading.json");
        await Export(small, target);
        byte[] before = File.ReadAllBytes(target);
        using var run = new CancellationTokenSource();
        var progress = new InlineProgress(p =>
        {
            if (p.Stage == WorkProgress.Reading && p.Done == 5)
                run.Cancel();
        });
        await Expect<OperationCanceledException>(() => Export(large, target, progress, run.Token, slow: true));
        Require(File.ReadAllBytes(target).SequenceEqual(before), "Прежняя копия была изменена.");
    });

    await Check("Отмена на стадии записи сохраняет старую копию и убирает временный файл", async () =>
    {
        string folder = Directory.CreateDirectory(Path.Combine(scratch, "write-cancel")).FullName;
        string target = Path.Combine(folder, "races.json");
        await Export(small, target);
        byte[] before = File.ReadAllBytes(target);
        using var run = new CancellationTokenSource();
        string? temporary = null;
        var progress = new InlineProgress(p =>
        {
            if (p.Stage != WorkProgress.Writing) return;

            temporary = Directory.EnumerateFiles(folder, ".race-export-*.tmp").SingleOrDefault();
            run.Cancel();
        });
        await Expect<OperationCanceledException>(() => Export(large, target, progress, run.Token));
        Require(temporary is not null, "Временный файл должен находиться рядом с готовым JSON.");
        Require(File.ReadAllBytes(target).SequenceEqual(before), "Прежняя копия была изменена.");
        Require(Directory.GetFileSystemEntries(folder).Length == 1, "Остался временный файл.");
    });

    await Check("Ошибка чтения для экспорта сохраняет прежнюю копию", async () =>
    {
        string target = Path.Combine(scratch, "read-error.json");
        await Export(small, target);
        byte[] before = File.ReadAllBytes(target);
        await Expect<SqliteException>(() => Export(damaged, target));
        Require(File.ReadAllBytes(target).SequenceEqual(before), "Прежняя копия была изменена.");
    });

    await Check("Успешный экспорт заменяет прежнюю копию без временного файла", async () =>
    {
        string folder = Directory.CreateDirectory(Path.Combine(scratch, "replace")).FullName;
        string target = Path.Combine(folder, "races.json");
        await Export(small, target);
        Require(await Export(large, target) == 120, "Ожидалось 120 записей после замены.");
        Require((await ReadCopy(target)).Count == 120, "Прежняя копия не заменена.");
        Require(Directory.GetFileSystemEntries(folder).Length == 1, "Остался временный файл.");
    });

    await Check("Экспорт с заранее отменённым токеном не создаёт копию", async () =>
    {
        string target = Path.Combine(scratch, "pre-cancelled.json");
        using var run = new CancellationTokenSource();
        run.Cancel();
        await Expect<OperationCanceledException>(() => Export(large, target, token: run.Token));
        Require(!File.Exists(target), "Несмотря на отмену появилась копия.");
    });
}
finally
{
    Directory.Delete(scratch, recursive: true);
}

Console.WriteLine();
Console.WriteLine($"Пройдено {passed} из {passed + failed} программных проверок RaceData.");
return failed == 0 ? 0 : 1;

async Task Check(string name, Func<Task> test)
{
    try
    {
        await test();
        passed++;
        Console.WriteLine($"[OK] {name}");
    }
    catch (Exception ex)
    {
        failed++;
        Console.WriteLine($"[СБОЙ] {name}. {ex.GetType().Name}: {ex.Message}");
    }
}

Task<List<RaceResult>> Load(string path, IProgress<WorkProgress>? progress = null, CancellationToken token = default, bool slow = false)
    => transfer.LoadAsync(path, slow, progress ?? noProgress, token);

Task<int> Export(string path, string target, IProgress<WorkProgress>? progress = null, CancellationToken token = default, bool slow = false)
    => transfer.ExportAsync(path, target, slow, progress ?? noProgress, token);

static (long, string, string, string, int) Fields(RaceResult row)
    => (row.Id, row.Driver, row.Car, row.Track, row.LapSeconds);

static void Require(bool condition, string message)
{
    if (!condition)
        throw new InvalidOperationException(message);
}

static async Task Expect<TException>(Func<Task> operation) where TException : Exception
{
    try
    {
        await operation();
    }
    catch (TException)
    {
        return;
    }
    throw new InvalidOperationException($"Ожидалось исключение {typeof(TException).Name}.");
}

static async Task<List<RaceResult>> ReadCopy(string path)
{
    await using var stream = File.OpenRead(path);
    return await JsonSerializer.DeserializeAsync<List<RaceResult>>(stream)
        ?? throw new InvalidDataException("Ожидался JSON-массив записей.");
}

string CreateJournal(string name, params (long Id, string Driver, string Car, string Track, int Seconds)[] rows)
{
    string path = Path.Combine(scratch, name);
    var settings = new SqliteConnectionStringBuilder { DataSource = path, Pooling = false };
    using var connection = new SqliteConnection(settings.ToString());
    connection.Open();

    using var create = connection.CreateCommand();
    create.CommandText = "CREATE TABLE RaceResults (Id INTEGER, Driver TEXT, Car TEXT, Track TEXT, LapSeconds INTEGER)";
    create.ExecuteNonQuery();

    foreach (var row in rows)
    {
        using var insert = connection.CreateCommand();
        insert.CommandText = "INSERT INTO RaceResults VALUES ($id, $driver, $car, $track, $seconds)";
        insert.Parameters.AddWithValue("$id", row.Id);
        insert.Parameters.AddWithValue("$driver", row.Driver);
        insert.Parameters.AddWithValue("$car", row.Car);
        insert.Parameters.AddWithValue("$track", row.Track);
        insert.Parameters.AddWithValue("$seconds", row.Seconds);
        insert.ExecuteNonQuery();
    }

    return path;
}

// В консольных проверках прогресс доставляется сразу, чтобы отменять точно на выбранной записи.
sealed class InlineProgress(Action<WorkProgress> report) : IProgress<WorkProgress>
{
    public void Report(WorkProgress value) => report(value);
}
