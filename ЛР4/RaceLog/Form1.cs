using System.Diagnostics;
using RaceData;

namespace RaceLog;

public partial class Form1 : Form
{
    private readonly RaceTransfer transfer = new();
    private List<RaceResult> allRows = new();
    private CancellationTokenSource? active;
    private int pingCount;

    public Form1()
    {
        InitializeComponent();
        gridResults.AutoGenerateColumns = false;
        txtSource.Text = Path.Combine(AppContext.BaseDirectory, "Данные", "Заезды.db");
        cmbTrack.Items.Add(RaceRules.AllTracks);
        foreach (string track in RaceRules.Tracks)
            cmbTrack.Items.Add(track);

        cmbTrack.SelectedIndex = 0;
        ApplyFilter();
    }

    private void ChooseClicked(object? sender, EventArgs e)
    {
        if (active is not null) return;

        using var dialog = new OpenFileDialog
        {
            Title = "Выберите журнал заездов",
            InitialDirectory = Path.Combine(AppContext.BaseDirectory, "Данные"),
            Filter = "Базы SQLite (*.db;*.sqlite;*.sqlite3)|*.db;*.sqlite;*.sqlite3|Все файлы (*.*)|*.*",
            RestoreDirectory = true
        };
        if (dialog.ShowDialog(this) == DialogResult.OK)
            txtSource.Text = dialog.FileName;
    }

    private async void LoadClicked(object? sender, EventArgs e)
    {
        if (active is not null) return;

        string path = txtSource.Text.Trim();
        bool slowMode = chkSlow.Checked;
        CancellationTokenSource run = BeginOperation("Загрузка журнала…");
        IProgress<WorkProgress> progress = CreateProgress(run);
        Stopwatch timer = Stopwatch.StartNew();

        try
        {
            List<RaceResult> loaded = await transfer.LoadAsync(path, slowMode, progress, run.Token);
            run.Token.ThrowIfCancellationRequested();
            allRows = loaded;
            ApplyFilter();
            SetOutcome($"Загружено записей: {loaded.Count}", 100);
        }
        catch (OperationCanceledException)
        {
            SetOutcome("Загрузка отменена.", 0);
        }
        catch (Exception ex)
        {
            SetOutcome($"Ошибка загрузки: {ex.Message}", 0);
        }
        finally
        {
            FinishOperation(run, timer, slowMode);
        }
    }

    private async void ExportClicked(object? sender, EventArgs e)
    {
        if (active is not null) return;

        using var dialog = new SaveFileDialog
        {
            Title = "Сохранить копию журнала",
            FileName = "Заезды",
            Filter = "Копия JSON (*.json)|*.json|Все файлы (*.*)|*.*",
            DefaultExt = "json",
            AddExtension = true,
            RestoreDirectory = true
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        string path = txtSource.Text.Trim();
        string target = dialog.FileName;
        bool slowMode = chkSlow.Checked;
        CancellationTokenSource run = BeginOperation("Подготовка экспорта…");
        IProgress<WorkProgress> progress = CreateProgress(run);
        Stopwatch timer = Stopwatch.StartNew();

        try
        {
            int count = await transfer.ExportAsync(path, target, slowMode, progress, run.Token);
            SetOutcome($"Экспортировано записей: {count}", 100);
        }
        catch (OperationCanceledException)
        {
            SetOutcome("Экспорт отменён.", 0);
        }
        catch (Exception ex)
        {
            SetOutcome($"Ошибка экспорта: {ex.Message}", 0);
        }
        finally
        {
            FinishOperation(run, timer, slowMode);
        }
    }

    private CancellationTokenSource BeginOperation(string status)
    {
        var run = new CancellationTokenSource();
        active = run;
        SetOperationControls(isBusy: true);
        SetOutcome(status, 0);
        lblTime.Text = "Время: измеряется…";
        return run;
    }

    private IProgress<WorkProgress> CreateProgress(CancellationTokenSource run)
    {
        return new Progress<WorkProgress>(p =>
        {
            if (active != run || run.IsCancellationRequested) return;

            if (p.Stage == WorkProgress.Writing)
            {
                bar.Style = ProgressBarStyle.Marquee;
                lblStatus.Text = p.Stage;
            }
            else
            {
                bar.Style = ProgressBarStyle.Continuous;
                bar.Value = p.Percent;
                lblStatus.Text = $"{p.Stage}: {p.Done} из {p.Total} ({p.Percent} %)";
            }
        });
    }

    private void SetOutcome(string status, int percent)
    {
        bar.Style = ProgressBarStyle.Continuous;
        bar.Value = percent;
        lblStatus.Text = status;
    }

    private void FinishOperation(CancellationTokenSource run, Stopwatch timer, bool slowMode)
    {
        active = null;
        run.Dispose();
        timer.Stop();
        SetOperationControls(isBusy: false);
        string mode = slowMode ? "вкл." : "выкл.";
        lblTime.Text = $"Время: {timer.Elapsed.TotalMilliseconds:N0} мс  ·  Учебная задержка: {mode}";
    }

    private void SetOperationControls(bool isBusy)
    {
        txtSource.ReadOnly = isBusy;
        btnChoose.Enabled = !isBusy;
        btnLoad.Enabled = !isBusy;
        btnExport.Enabled = !isBusy;
        chkSlow.Enabled = !isBusy;
        btnCancel.Enabled = isBusy;
    }

    private void CancelClicked(object? sender, EventArgs e)
    {
        active?.Cancel();
        btnCancel.Enabled = false;
        lblStatus.Text = "Ожидаем завершения отмены…";
    }

    private void MainFormClosing(object? sender, FormClosingEventArgs e)
    {
        if (active is null) return;

        e.Cancel = true;
        active.Cancel();
        btnCancel.Enabled = false;
        lblStatus.Text = "Дождитесь отмены и закройте окно ещё раз.";
    }

    private void ApplyFilter()
    {
        string track = cmbTrack.SelectedItem as string ?? RaceRules.AllTracks;
        List<RaceResult> visible = track == RaceRules.AllTracks
            ? new List<RaceResult>(allRows)
            : allRows.Where(row => row.Track == track).ToList();

        source.DataSource = visible;
        gridResults.ClearSelection();
        lblCount.Text = $"Показано: {visible.Count}   Всего: {allRows.Count}";
    }

    private void FilterClicked(object? sender, EventArgs e) => ApplyFilter();

    private void FormShown(object? sender, EventArgs e) => gridResults.ClearSelection();

    private void LayoutSizeChanged(object? sender, EventArgs e)
    {
        int width = rootLayout.ClientSize.Width - rootLayout.Padding.Horizontal - lblStatus.Margin.Horizontal;
        lblStatus.MaximumSize = new Size(Math.Max(100, width), 0);
    }

    private void PingClicked(object? sender, EventArgs e)
    {
        pingCount++;
        lblPing.Text = $"Нажатий: {pingCount}";
    }
}
