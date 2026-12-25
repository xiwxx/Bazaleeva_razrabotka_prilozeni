namespace RaceLog;

public partial class Form1 : Form
{
    // Полный журнал из базы; поле существует только до закрытия приложения.
    private List<RaceResult> allResults = new List<RaceResult>();

    // Единственная зависимость формы от хранилища.
    private readonly RaceRepository repository;

    public Form1()
    {
        InitializeComponent();

        // Постоянное хранилище в LocalApplicationData, а не в папке сборки.
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "RaceLogLab2");
        Directory.CreateDirectory(folder);
        string databasePath = Path.Combine(folder, "racelog.db");
        lblStorage.Text = databasePath;

        repository = new RaceRepository(databasePath);
        repository.Initialize();

        cmbCar.SelectedIndex = 0;
        cmbTrack.SelectedIndex = 0;
        cmbTrackFilter.SelectedIndex = 0;

        // Столбцы заданы вручную, поэтому автоматические отключаем.
        gridResults.AutoGenerateColumns = false;
        source.DataSource = allResults;
        gridResults.DataSource = source;

        Reload();
    }

    // ---------- Общая часть: чтение базы и представление ----------

    /// <summary>Перечитывает журнал из базы и обновляет таблицу.</summary>
    private void Reload()
    {
        try
        {
            allResults = repository.GetAll();
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Ошибка чтения базы: " + ex.Message;
            allResults = new List<RaceResult>();
        }
        ApplyFilter();
    }

    /// <summary>Применяет поиск и фильтр, снимает выделение, показывает счётчики.</summary>
    private void ApplyFilter()
    {
        string track = cmbTrackFilter.SelectedItem?.ToString() ?? "";
        source.DataSource = RaceQuery.Apply(allResults, txtSearch.Text, track);
        gridResults.ClearSelection();
        lblStatus.Text = $"Показано: {source.Count}. Всего: {allResults.Count}.";
    }

    /// <summary>Выбранная в таблице запись или null, если выделения нет.</summary>
    private RaceResult? SelectedRow()
    {
        if (gridResults.SelectedRows.Count != 1)
        {
            return null;
        }
        return gridResults.SelectedRows[0].DataBoundItem as RaceResult;
    }

    /// <summary>Читает поля ввода в новый объект. Не меняет выбранную запись и не выполняет SQL.</summary>
    private RaceResult? ReadInput(long id)
    {
        string timeText = txtSeconds.Text.Trim();
        if (!int.TryParse(timeText, out int seconds))
        {
            lblStatus.Text = "Время должно быть целым числом";
            txtSeconds.Focus();
            return null;
        }

        return new RaceResult
        {
            Id = id,
            Driver = txtDriver.Text.Trim(),
            Car = cmbCar.Text,
            Track = cmbTrack.Text,
            LapSeconds = seconds
        };
    }

    /// <summary>Очищает поля ввода и возвращает фокус имени. Журнал не трогает.</summary>
    private void ClearInput()
    {
        txtDriver.Clear();
        txtSeconds.Clear();
        cmbCar.SelectedIndex = 0;
        cmbTrack.SelectedIndex = 0;
        txtDriver.Focus();
    }

    // ---------- Добавление, правка, удаление ----------

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        RaceResult? row = ReadInput(0);
        if (row is null)
        {
            return;
        }

        try
        {
            RaceRules.Validate(row);
            long id = repository.Add(row);
            Reload();
            ClearInput();
            lblStatus.Text = $"Добавлена запись Id {id}.";
        }
        catch (ArgumentException ex)
        {
            lblStatus.Text = ex.Message;
            if (string.IsNullOrWhiteSpace(txtDriver.Text.Trim()))
            {
                txtDriver.Focus();
            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Ошибка добавления: " + ex.Message;
        }
    }

    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        RaceResult? selected = SelectedRow();
        if (selected is null)
        {
            lblStatus.Text = "Сначала выберите запись в таблице";
            return;
        }

        RaceResult? row = ReadInput(selected.Id);
        if (row is null)
        {
            return;
        }

        try
        {
            RaceRules.Validate(row);
            repository.Update(row);
            Reload();
            ClearInput();
            lblStatus.Text = $"Запись Id {row.Id} изменена.";
        }
        catch (ArgumentException ex)
        {
            lblStatus.Text = ex.Message;
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Ошибка правки: " + ex.Message;
        }
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        RaceResult? selected = SelectedRow();
        if (selected is null)
        {
            lblStatus.Text = "Сначала выберите запись в таблице";
            return;
        }

        DialogResult answer = MessageBox.Show(
            $"Удалить запись Id {selected.Id}: {selected.Driver}?",
            "Подтверждение удаления",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (answer != DialogResult.Yes)
        {
            lblStatus.Text = "Удаление отменено.";
            return;
        }

        try
        {
            repository.Delete(selected.Id);
            Reload();
            ClearInput();
            lblStatus.Text = $"Запись Id {selected.Id} удалена.";
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Ошибка удаления: " + ex.Message;
        }
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        ClearInput();
        gridResults.ClearSelection();
        lblStatus.Text = "Поля и выделение очищены.";
    }

    private void btnReload_Click(object? sender, EventArgs e)
    {
        Reload();
    }

    // ---------- Выбор строки в таблице ----------

    private void gridResults_SelectionChanged(object? sender, EventArgs e)
    {
        if (gridResults.SelectedRows.Count != 1)
        {
            return;
        }

        RaceResult? row = gridResults.SelectedRows[0].DataBoundItem as RaceResult;
        if (row is null)
        {
            return;
        }

        txtDriver.Text = row.Driver;
        cmbCar.SelectedItem = row.Car;
        cmbTrack.SelectedItem = row.Track;
        txtSeconds.Text = row.LapSeconds.ToString();
    }

    // ---------- Поиск и фильтр ----------

    private void btnFilter_Click(object? sender, EventArgs e)
    {
        ApplyFilter();
    }

    private void btnResetFilter_Click(object? sender, EventArgs e)
    {
        txtSearch.Clear();
        cmbTrackFilter.SelectedIndex = 0;
        ApplyFilter();
    }

    // ---------- Копии журнала: сохранение ----------

    private void btnSaveJson_Click(object? sender, EventArgs e)
    {
        SaveCopy("JSON", "Файл JSON (*.json)|*.json", RaceTransfer.SaveJson);
    }

    private void btnSaveXml_Click(object? sender, EventArgs e)
    {
        SaveCopy("XML", "Файл XML (*.xml)|*.xml", RaceTransfer.SaveXml);
    }

    /// <summary>Диалог сохранения копии всего журнала, а не только видимых строк.</summary>
    private void SaveCopy(string kind, string filter, Action<string, List<RaceResult>> save)
    {
        using SaveFileDialog dialog = new SaveFileDialog
        {
            Title = "Сохранение копии журнала (" + kind + ")",
            Filter = filter
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        if (string.Equals(dialog.FileName, lblStorage.Text, StringComparison.OrdinalIgnoreCase))
        {
            lblStatus.Text = "Нельзя перезаписать файл базы SQLite.";
            return;
        }

        try
        {
            List<RaceResult> rows = repository.GetAll();
            save(dialog.FileName, rows);
            lblStatus.Text = $"Копия {kind} сохранена: {rows.Count} записей.";
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Ошибка сохранения: " + ex.Message;
        }
    }

    // ---------- Копии журнала: восстановление ----------

    private void btnLoadJson_Click(object? sender, EventArgs e)
    {
        RestoreCopy("JSON", "Файл JSON (*.json)|*.json", RaceTransfer.LoadJson);
    }

    private void btnLoadXml_Click(object? sender, EventArgs e)
    {
        RestoreCopy("XML", "Файл XML (*.xml)|*.xml", RaceTransfer.LoadXml);
    }

    /// <summary>Диалог восстановления: чтение, проверка, подтверждение, замена журнала.</summary>
    private void RestoreCopy(string kind, string filter, Func<string, List<RaceResult>?> load)
    {
        using OpenFileDialog dialog = new OpenFileDialog
        {
            Title = "Восстановление журнала из копии (" + kind + ")",
            Filter = filter
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        List<RaceResult>? copy;
        try
        {
            copy = load(dialog.FileName);
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Копия не прочитана: " + ex.Message;
            return;
        }

        try
        {
            RaceRules.ValidateImport(copy);
        }
        catch (ArgumentException ex)
        {
            lblStatus.Text = "Копия не принята: " + ex.Message;
            return;
        }

        DialogResult answer = MessageBox.Show(
            $"Текущий журнал ({allResults.Count} записей) будет полностью заменён копией из {copy!.Count} записей. Продолжить?",
            "Восстановление журнала",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (answer != DialogResult.Yes)
        {
            lblStatus.Text = "Восстановление отменено.";
            return;
        }

        try
        {
            repository.ReplaceAll(copy);
            txtSearch.Clear();
            cmbTrackFilter.SelectedIndex = 0;
            Reload();
            lblStatus.Text = $"Журнал восстановлен: {copy.Count} записей.";
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Ошибка восстановления: " + ex.Message;
        }
    }
}
