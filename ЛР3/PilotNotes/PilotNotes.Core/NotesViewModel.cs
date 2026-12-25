using System.Collections.ObjectModel;
using System.ComponentModel;

namespace PilotNotes.Core;

/// <summary>
/// Общая ViewModel заметок для MAUI и Avalonia. Хранит ввод, поиск,
/// выбор, видимые заметки и сообщения. Не ссылается на визуальные
/// библиотеки и элементы управления, поэтому проверяется без окна.
/// </summary>
public class NotesViewModel : INotifyPropertyChanged
{
    private readonly INoteStore store;

    // Полный журнал хранится отдельно от видимых заметок,
    // иначе поиск уничтожил бы скрытые записи.
    private readonly List<Note> allNotes = new List<Note>();

    private string draft = "";
    private string query = "";
    private Note? selectedNote;
    private string status = "";
    private bool isDirty = false;

    public event PropertyChangedEventHandler? PropertyChanged;

    public NotesViewModel(INoteStore store)
    {
        this.store = store;

        AddCommand = new RelayCommand(Add, () => !string.IsNullOrWhiteSpace(Draft));
        DeleteCommand = new RelayCommand(Delete, () => SelectedNote is not null);
        SearchCommand = new RelayCommand(Search);
        ResetSearchCommand = new RelayCommand(ResetSearch);
        SaveCommand = new RelayCommand(Save);
        LoadCommand = new RelayCommand(Load, () => !IsDirty);
    }

    // ---------- Свойства с уведомлениями ----------

    /// <summary>Текст новой заметки. После успешного добавления очищается.</summary>
    public string Draft
    {
        get { return draft; }
        set
        {
            if (draft == value) return;
            draft = value ?? "";
            Changed(nameof(Draft));
            AddCommand.Refresh();
        }
    }

    /// <summary>Строка поиска.</summary>
    public string Query
    {
        get { return query; }
        set
        {
            if (query == value) return;
            query = value ?? "";
            Changed(nameof(Query));
        }
    }

    /// <summary>Выбранная заметка или null.</summary>
    public Note? SelectedNote
    {
        get { return selectedNote; }
        set
        {
            if (ReferenceEquals(selectedNote, value)) return;
            selectedNote = value;
            Changed(nameof(SelectedNote));
            DeleteCommand.Refresh();
        }
    }

    /// <summary>Сообщение о результате последнего действия.</summary>
    public string Status
    {
        get { return status; }
        set
        {
            if (status == value) return;
            status = value ?? "";
            Changed(nameof(Status));
        }
    }

    /// <summary>Состав списка менялся после последнего успешного сохранения.</summary>
    public bool IsDirty
    {
        get { return isDirty; }
        private set
        {
            if (isDirty == value) return;
            isDirty = value;
            Changed(nameof(IsDirty));
            Changed(nameof(SaveState));
            LoadCommand.Refresh();
        }
    }

    /// <summary>Список для экрана: результат поиска по полному журналу.</summary>
    public ObservableCollection<Note> VisibleNotes { get; } = new ObservableCollection<Note>();

    /// <summary>Вычисляемое пояснение о количестве записей.</summary>
    public string CountText
    {
        get { return $"Показано: {VisibleNotes.Count}. Всего: {allNotes.Count}."; }
    }

    /// <summary>Вычисляемое пояснение о состоянии сохранения.</summary>
    public string SaveState
    {
        get { return IsDirty ? "Есть несохранённые изменения" : "Изменения сохранены"; }
    }

    // ---------- Команды ----------

    public RelayCommand AddCommand { get; }
    public RelayCommand DeleteCommand { get; }
    public RelayCommand SearchCommand { get; }
    public RelayCommand ResetSearchCommand { get; }
    public RelayCommand SaveCommand { get; }
    public RelayCommand LoadCommand { get; }

    // ---------- Логика ----------

    /// <summary>Пересобирает VisibleNotes по текущему запросу и снимает выбор.</summary>
    private void RebuildVisible()
    {
        SelectedNote = null;
        VisibleNotes.Clear();
        foreach (Note note in NoteRules.Find(allNotes, Query))
        {
            VisibleNotes.Add(note);
        }
        Changed(nameof(CountText));
    }

    private void Add()
    {
        string text;
        try
        {
            text = NoteRules.CleanText(Draft);
        }
        catch (ArgumentException ex)
        {
            Status = ex.Message;
            return;
        }

        Note note = new Note { Id = NoteRules.NextId(allNotes), Text = text };
        allNotes.Add(note);
        IsDirty = true;

        Draft = "";
        Status = "Заметка добавлена.";
        RebuildVisible();
    }

    private void Delete()
    {
        Note? selected = SelectedNote;
        if (selected is null)
        {
            Status = "Сначала выберите заметку.";
            return;
        }

        Note? found = allNotes.FirstOrDefault(n => n.Id == selected.Id);
        if (found is null)
        {
            Status = "Заметка не найдена.";
            return;
        }

        allNotes.Remove(found);
        IsDirty = true;

        Status = "Заметка удалена.";
        RebuildVisible();
    }

    private void Search()
    {
        RebuildVisible();
        Status = "Поиск применён.";
    }

    private void ResetSearch()
    {
        Query = "";
        RebuildVisible();
        Status = "Поиск сброшен.";
    }

    private void Save()
    {
        try
        {
            store.Save(allNotes);
            IsDirty = false;
            Status = "Сохранено заметок: " + allNotes.Count + ".";
        }
        catch (Exception ex)
        {
            Status = "Ошибка сохранения: " + ex.Message;
        }
    }

    private void Load()
    {
        if (IsDirty)
        {
            Status = "Сначала сохраните изменения.";
            return;
        }

        try
        {
            List<Note> loaded = store.Load();
            allNotes.Clear();
            foreach (Note note in loaded)
            {
                allNotes.Add(note);
            }

            Query = "";
            Draft = "";
            SelectedNote = null;
            IsDirty = false;
            Status = "Загружено заметок: " + allNotes.Count + ".";
            RebuildVisible();
        }
        catch (Exception ex)
        {
            Status = "Ошибка загрузки: " + ex.Message;
        }
    }

    private void Changed(string name)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
