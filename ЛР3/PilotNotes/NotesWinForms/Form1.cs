using PilotNotes.Core;

namespace NotesWinForms;

public partial class Form1 : Form
{
    // Полный журнал. Видимый список назначается списку при каждом показе,
    // поэтому полный журнал хранится отдельно.
    private List<Note> allNotes = new List<Note>();

    private readonly JsonNoteStore store;
    private bool isDirty = false;

    public Form1()
    {
        InitializeComponent();

        // Строки для показа не нужно собирать вручную из Id и Text.
        lstNotes.DisplayMember = nameof(Note.Text);

        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "PilotNotes.WinForms");
        Directory.CreateDirectory(folder);
        store = new JsonNoteStore(Path.Combine(folder, "notes.json"));
        lblPath.Text = "Файл: " + Path.Combine(folder, "notes.json");

        UpdateSaveState();
        try
        {
            // Начальная загрузка один раз при создании окна.
            allNotes = store.Load();
            lblStatus.Text = "Загружено заметок: " + allNotes.Count + ".";
        }
        catch (Exception ex)
        {
            // Ошибка чтения не очищает список: он и так пуст при запуске.
            lblStatus.Text = "Ошибка загрузки: " + ex.Message;
        }
        RenderNotes();
        UpdateButtons();
    }

    // ---------- Показ и доступность ----------

    /// <summary>Назначает списку результат поиска и снимает выбор.</summary>
    private void RenderNotes()
    {
        lstNotes.DataSource = NoteRules.Find(allNotes, txtQuery.Text);
        lstNotes.ClearSelected();
        lblCount.Text = $"Показано: {lstNotes.Items.Count}. Всего: {allNotes.Count}.";
    }

    /// <summary>Обновляет доступность добавления, удаления и загрузки.</summary>
    private void UpdateButtons()
    {
        btnAdd.Enabled = !string.IsNullOrWhiteSpace(txtDraft.Text);
        btnDelete.Enabled = lstNotes.SelectedItem is not null;
        btnLoad.Enabled = !isDirty;
    }

    private void UpdateSaveState()
    {
        lblSaveState.Text = isDirty ? "Есть несохранённые изменения" : "Изменения сохранены";
    }

    // ---------- Обработчики кнопок ----------

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        string text;
        try
        {
            text = NoteRules.CleanText(txtDraft.Text);
        }
        catch (ArgumentException ex)
        {
            lblStatus.Text = ex.Message;
            return;
        }

        allNotes.Add(new Note { Id = NoteRules.NextId(allNotes), Text = text });
        isDirty = true;

        txtDraft.Clear();
        lblStatus.Text = "Заметка добавлена.";
        RenderNotes();
        UpdateSaveState();
        UpdateButtons();
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        Note? selected = lstNotes.SelectedItem as Note;
        if (selected is null)
        {
            lblStatus.Text = "Сначала выберите заметку.";
            return;
        }

        // Удаление действует только на выбранный объект по Id,
        // а не на первый объект с тем же текстом.
        Note? found = allNotes.FirstOrDefault(n => n.Id == selected.Id);
        if (found is null)
        {
            lblStatus.Text = "Заметка не найдена.";
            return;
        }

        allNotes.Remove(found);
        isDirty = true;

        lblStatus.Text = "Заметка удалена.";
        RenderNotes();
        UpdateSaveState();
        UpdateButtons();
    }

    private void btnSearch_Click(object? sender, EventArgs e)
    {
        RenderNotes();
        lblStatus.Text = "Поиск применён.";
    }

    private void btnReset_Click(object? sender, EventArgs e)
    {
        txtQuery.Clear();
        RenderNotes();
        lblStatus.Text = "Поиск сброшен.";
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        try
        {
            // Сохраняется весь журнал, а не результат поиска.
            store.Save(allNotes);
            isDirty = false;
            lblStatus.Text = "Сохранено заметок: " + allNotes.Count + ".";
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Ошибка сохранения: " + ex.Message;
        }
        UpdateSaveState();
        UpdateButtons();
    }

    private void btnLoad_Click(object? sender, EventArgs e)
    {
        if (isDirty)
        {
            lblStatus.Text = "Сначала сохраните изменения.";
            return;
        }

        try
        {
            // Список заменяется только после успешного чтения и проверки.
            List<Note> loaded = store.Load();
            allNotes = loaded;
            txtQuery.Clear();
            txtDraft.Clear();
            lblStatus.Text = "Загружено заметок: " + allNotes.Count + ".";
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Ошибка загрузки: " + ex.Message;
        }
        RenderNotes();
        UpdateButtons();
    }

    // ---------- События ввода и выбора ----------

    private void txtDraft_TextChanged(object? sender, EventArgs e)
    {
        UpdateButtons();
    }

    private void lstNotes_SelectedIndexChanged(object? sender, EventArgs e)
    {
        UpdateButtons();
    }
}
