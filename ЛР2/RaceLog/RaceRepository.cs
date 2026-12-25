using Microsoft.Data.Sqlite;

namespace RaceLog;

/// <summary>
/// Хранилище журнала в SQLite. SQL находится здесь, а не в обработчиках формы.
/// </summary>
public class RaceRepository
{
    private readonly string connectionString;

    public RaceRepository(string databasePath)
    {
        SqliteConnectionStringBuilder builder = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath
        };
        connectionString = builder.ToString();
    }

    /// <summary>Создаёт таблицу, если её ещё нет. Существующие данные не стирает.</summary>
    public void Initialize()
    {
        using SqliteConnection connection = new SqliteConnection(connectionString);
        connection.Open();

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS RaceResults (
                Id INTEGER PRIMARY KEY,
                Driver TEXT NOT NULL,
                Car TEXT NOT NULL,
                Track TEXT NOT NULL,
                LapSeconds INTEGER NOT NULL
                    CHECK(LapSeconds BETWEEN 30 AND 600)
            );";
        command.ExecuteNonQuery();
    }

    /// <summary>Возвращает все записи журнала в порядке Id.</summary>
    public List<RaceResult> GetAll()
    {
        List<RaceResult> rows = new List<RaceResult>();

        using SqliteConnection connection = new SqliteConnection(connectionString);
        connection.Open();

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT Id, Driver, Car, Track, LapSeconds FROM RaceResults ORDER BY Id";

        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            rows.Add(new RaceResult
            {
                Id = reader.GetInt64(0),
                Driver = reader.GetString(1),
                Car = reader.GetString(2),
                Track = reader.GetString(3),
                LapSeconds = reader.GetInt32(4)
            });
        }

        return rows;
    }

    /// <summary>Добавляет запись. Id назначается SQLite и возвращается.</summary>
    public long Add(RaceResult row)
    {
        RaceRules.Validate(row);

        using SqliteConnection connection = new SqliteConnection(connectionString);
        connection.Open();

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO RaceResults (Driver, Car, Track, LapSeconds)
            VALUES ($driver, $car, $track, $lapSeconds);";
        command.Parameters.AddWithValue("$driver", row.Driver);
        command.Parameters.AddWithValue("$car", row.Car);
        command.Parameters.AddWithValue("$track", row.Track);
        command.Parameters.AddWithValue("$lapSeconds", row.LapSeconds);
        command.ExecuteNonQuery();

        using SqliteCommand selectId = connection.CreateCommand();
        selectId.CommandText = "SELECT last_insert_rowid();";
        return (long)selectId.ExecuteScalar()!;
    }

    /// <summary>Изменяет запись с указанным Id. Id не меняется.</summary>
    public void Update(RaceResult row)
    {
        RaceRules.Validate(row);

        using SqliteConnection connection = new SqliteConnection(connectionString);
        connection.Open();

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE RaceResults
            SET Driver=$driver, Car=$car, Track=$track, LapSeconds=$lapSeconds
            WHERE Id=$id;";
        command.Parameters.AddWithValue("$driver", row.Driver);
        command.Parameters.AddWithValue("$car", row.Car);
        command.Parameters.AddWithValue("$track", row.Track);
        command.Parameters.AddWithValue("$lapSeconds", row.LapSeconds);
        command.Parameters.AddWithValue("$id", row.Id);

        int affected = command.ExecuteNonQuery();
        if (affected != 1)
        {
            throw new InvalidOperationException($"Запись Id {row.Id} не найдена.");
        }
    }

    /// <summary>Удаляет запись с указанным Id.</summary>
    public void Delete(long id)
    {
        using SqliteConnection connection = new SqliteConnection(connectionString);
        connection.Open();

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "DELETE FROM RaceResults WHERE Id=$id;";
        command.Parameters.AddWithValue("$id", id);

        int affected = command.ExecuteNonQuery();
        if (affected != 1)
        {
            throw new InvalidOperationException($"Запись Id {id} не найдена.");
        }
    }

    /// <summary>
    /// Заменяет весь журнал копией в одной транзакции.
    /// Удаление прежних строк и вставка новых выполняются атомарно:
    /// Commit происходит только после успеха всех команд,
    /// при исключении using откатывает незавершённую транзакцию.
    /// </summary>
    public void ReplaceAll(List<RaceResult>? rows)
    {
        RaceRules.ValidateImport(rows);

        using SqliteConnection connection = new SqliteConnection(connectionString);
        connection.Open();

        using SqliteTransaction transaction = connection.BeginTransaction();

        using (SqliteCommand delete = connection.CreateCommand())
        {
            delete.Transaction = transaction;
            delete.CommandText = "DELETE FROM RaceResults;";
            delete.ExecuteNonQuery();
        }

        foreach (RaceResult row in rows!)
        {
            using SqliteCommand insert = connection.CreateCommand();
            insert.Transaction = transaction;
            insert.CommandText = @"
                INSERT INTO RaceResults (Id, Driver, Car, Track, LapSeconds)
                VALUES ($id, $driver, $car, $track, $lapSeconds);";
            insert.Parameters.AddWithValue("$id", row.Id);
            insert.Parameters.AddWithValue("$driver", row.Driver);
            insert.Parameters.AddWithValue("$car", row.Car);
            insert.Parameters.AddWithValue("$track", row.Track);
            insert.Parameters.AddWithValue("$lapSeconds", row.LapSeconds);
            insert.ExecuteNonQuery();
        }

        transaction.Commit();
    }
}
