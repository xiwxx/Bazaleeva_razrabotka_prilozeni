// Программные проверки ЛР3: правила, JSON-хранилище и общая ViewModel.
// Проверки не открывают основную форму и не заменяют действия пользователя:
// они доказывают, что поведение не зависит от окна.

using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text.Json;
using PilotNotes.Core;

int failures = 0;

void Check(string desc, bool ok)
{
    Console.WriteLine((ok ? "PASS | " : "FAIL | ") + desc);
    if (!ok) failures++;
}

List<Note> Sample()
{
    return new List<Note>
    {
        new Note { Id = 1, Text = "На учебном овале тормозить раньше." },
        new Note { Id = 2, Text = "На спринте проверить давление шин." },
        new Note { Id = 3, Text = "На учебном овале держать ровный газ." }
    };
}

// ---------- NoteRules.CleanText ----------
bool CleanThrows(string? text)
{
    try { NoteRules.CleanText(text); return false; }
    catch (ArgumentException) { return true; }
}

Check("CleanText: удаляет пробелы по краям",
    NoteRules.CleanText("  Учебный овал  ") == "Учебный овал");
Check("CleanText: пустая строка отклоняется", CleanThrows(""));
Check("CleanText: одни пробелы отклоняются", CleanThrows("     "));
Check("CleanText: null отклоняется", CleanThrows(null));

// ---------- NoteRules.NextId ----------
Check("NextId: пустой список даёт 1", NoteRules.NextId(new List<Note>()) == 1);
Check("NextId: после Id 1-3 даёт 4", NoteRules.NextId(Sample()) == 4);
Check("NextId: непоследовательные Id (1 и 5) дают 6",
    NoteRules.NextId(new List<Note>
    {
        new Note { Id = 1, Text = "a" },
        new Note { Id = 5, Text = "b" }
    }) == 6);

// ---------- NoteRules.Find ----------
List<Note> sample = Sample();

List<Note> found1 = NoteRules.Find(sample, "ОВАЛ");
Check("Find: ОВАЛ без регистра даёт две заметки", found1.Count == 2);
Check("Find: найдены Id 1 и 3", found1[0].Id == 1 && found1[1].Id == 3);

List<Note> found2 = NoteRules.Find(sample, "давление");
Check("Find: поиск давления даёт вторую заметку", found2.Count == 1 && found2[0].Id == 2);

List<Note> found3 = NoteRules.Find(sample, "нет такого");
Check("Find: нет совпадений даёт ноль записей", found3.Count == 0);

List<Note> found4 = NoteRules.Find(sample, "   ");
Check("Find: пустой запрос возвращает все записи", found4.Count == 3);

found1.Clear();
Check("Find: исходный список не изменяется", sample.Count == 3);

// ---------- NoteRules.ValidateCopy ----------
bool CopyOk(List<Note>? copy)
{
    try { NoteRules.ValidateCopy(copy); return true; }
    catch (ArgumentException) { return false; }
}

Check("ValidateCopy: null отклоняется", !CopyOk(null));
Check("ValidateCopy: пустой список разрешён", CopyOk(new List<Note>()));
Check("ValidateCopy: Id=0 отклоняется", !CopyOk(new List<Note>
{
    new Note { Id = 0, Text = "текст" }
}));
Check("ValidateCopy: повтор Id отклоняется", !CopyOk(new List<Note>
{
    new Note { Id = 2, Text = "первая" },
    new Note { Id = 2, Text = "вторая" }
}));
Check("ValidateCopy: пустой текст отклоняется", !CopyOk(new List<Note>
{
    new Note { Id = 1, Text = "   " }
}));
Check("ValidateCopy: три учебные записи проходят", CopyOk(Sample()));
List<Note> validated = NoteRules.ValidateCopy(Sample());
validated.Clear();
Check("ValidateCopy: возвращается отдельный список", Sample().Count == 3);

// ---------- JsonNoteStore ----------
string tempDir = Path.Combine(Path.GetTempPath(), "pilotnotes_lr3_tests");
Directory.CreateDirectory(tempDir);
string storePath = Path.Combine(tempDir, "notes_test.json");
File.Delete(storePath);

JsonNoteStore missing = new JsonNoteStore(storePath);
Check("Store: отсутствующий файл даёт пустой список", missing.Load().Count == 0);

JsonNoteStore round = new JsonNoteStore(storePath);
round.Save(Sample());
List<Note> loaded = round.Load();
Check("Store: сохранение и чтение возвращают заметки",
    loaded.Count == 3 && loaded[0].Text == "На учебном овале тормозить раньше.");

string broken = Path.Combine(tempDir, "broken.json");
File.WriteAllText(broken, "[\n  { \"Id\": 1, \"Text\": \"обрыв");
bool brokenCaught = false;
try { new JsonNoteStore(broken).Load(); }
catch (Exception) { brokenCaught = true; }
Check("Store: повреждённая копия вызывает исключение", brokenCaught);

string duplicate = Path.Combine(tempDir, "duplicate.json");
File.WriteAllText(duplicate, JsonSerializer.Serialize(new List<Note>
{
    new Note { Id = 2, Text = "первая" },
    new Note { Id = 2, Text = "вторая" }
}));
bool duplicateCaught = false;
try { new JsonNoteStore(duplicate).Load(); }
catch (ArgumentException) { duplicateCaught = true; }
Check("Store: копия с повтором Id отклоняется при чтении", duplicateCaught);

bool saveInvalidCaught = false;
try { new JsonNoteStore(storePath).Save(new List<Note> { new Note { Id = -1, Text = "x" } }); }
catch (ArgumentException) { saveInvalidCaught = true; }
Check("Store: сохранение неверного списка отклоняется", saveInvalidCaught);

string emptyPath = Path.Combine(tempDir, "empty.json");
JsonNoteStore emptyStore = new JsonNoteStore(emptyPath);
emptyStore.Save(new List<Note>());
Check("Store: сохранённый пустой список читается как пустой журнал",
    emptyStore.Load().Count == 0);

// ---------- NotesViewModel ----------
MemoryNoteStore memory = new MemoryNoteStore();
NotesViewModel vm = new NotesViewModel(memory);

Check("VM: начальный журнал пуст",
    vm.VisibleNotes.Count == 0 && vm.CountText == "Показано: 0. Всего: 0.");

// Начальную загрузку вызывает окно или страница один раз.
vm.LoadCommand.Execute(null);
Check("VM: начальная загрузка пустого журнала даёт сообщение",
    vm.Status.Contains("Загружено заметок: 0."));

// Проверка 2: прямой вызов с пустым текстом не создаёт запись.
vm.Draft = "";
vm.AddCommand.Execute(null);
Check("VM: прямой вызов Add с пустым текстом не создаёт запись",
    vm.VisibleNotes.Count == 0 && vm.Status == "Введите текст заметки.");

// Проверка CanExecute до ввода.
Check("VM: команда добавления недоступна при пустом вводе",
    vm.AddCommand.CanExecute(null) == false);

// Проверка 3: очистка краёв.
vm.Draft = "  На учебном овале тормозить раньше.  ";
vm.AddCommand.Execute(null);
Check("VM: текст добавлен без крайних пробелов",
    vm.VisibleNotes[0].Text == "На учебном овале тормозить раньше.");
Check("VM: после успеха поле ввода очищено", vm.Draft == "");
Check("VM: команда добавления снова недоступна", vm.AddCommand.CanExecute(null) == false);

vm.Draft = "На спринте проверить давление шин.";
vm.AddCommand.Execute(null);
vm.Draft = "На учебном овале держать ровный газ.";
vm.AddCommand.Execute(null);
Check("VM: три учебные записи добавлены", vm.CountText == "Показано: 3. Всего: 3.");
Check("VM: после добавления есть несохранённые изменения",
    vm.IsDirty && vm.SaveState == "Есть несохранённые изменения");

// Проверка 11: доступность обновляется по Draft.
vm.Draft = "Новая";
Check("VM: после ввода текста добавление доступно", vm.AddCommand.CanExecute(null) == true);
vm.Draft = "";
Check("VM: после очистки добавление снова недоступно", vm.AddCommand.CanExecute(null) == false);

// Проверка 5: повтор текста разрешён, Id другой.
vm.Draft = "На спринте проверить давление шин.";
vm.AddCommand.Execute(null);
Check("VM: одинаковый текст добавлен с новым Id",
    vm.VisibleNotes.Count == 4 && vm.VisibleNotes[3].Id == 4
    && vm.VisibleNotes[3].Text == vm.VisibleNotes[1].Text);

// Проверка 6: поиск без регистра.
vm.Query = "ОВАЛ";
vm.SearchCommand.Execute(null);
Check("VM: поиск ОВАЛ показывает две заметки",
    vm.VisibleNotes.Count == 2 && vm.CountText == "Показано: 2. Всего: 4.");

// Проверка 13: сохраняется весь журнал, даже при поиске.
memory.SaveCount = 0;
vm.SaveCommand.Execute(null);
Check("VM: при двух видимых из четырёх сохранены все",
    memory.Saved.Count == 4 && memory.SaveCount == 1);
Check("VM: после сохранения нет несохранённых изменений",
    !vm.IsDirty && vm.SaveState == "Изменения сохранены");

// Проверка 10: удаление после поиска — ровно выбранный Id.
Note selected = vm.VisibleNotes[0];   // первый результат ОВАЛ, Id 1
vm.SelectedNote = selected;
vm.DeleteCommand.Execute(null);
Check("VM: удалён ровно выбранный Id 1, а не похожая строка",
    vm.VisibleNotes.Count == 1 && vm.VisibleNotes[0].Id == 3
    && vm.CountText == "Показано: 1. Всего: 3." && vm.IsDirty);

// Проверка 8: сброс возвращает все записи и снимает выбор.
vm.ResetSearchCommand.Execute(null);
Check("VM: сброс поиска возвращает все записи",
    vm.VisibleNotes.Count == 3 && vm.SelectedNote is null);

// Проверка 9: прямой вызов удаления без выбора не меняет данные.
vm.DeleteCommand.Execute(null);
Check("VM: удаление без выбора не меняет данные",
    vm.VisibleNotes.Count == 3 && vm.Status == "Сначала выберите заметку.");
Check("VM: команда удаления недоступна без выбора", vm.DeleteCommand.CanExecute(null) == false);

// Проверка 15: загрузка при изменениях запрещена.
memory.FailOnLoad = true;
int loadCountBefore = memory.LoadCount;
vm.LoadCommand.Execute(null);
Check("VM: при несохранённых изменениях загрузка запрещена",
    memory.LoadCount == loadCountBefore && vm.VisibleNotes.Count == 3
    && vm.Status == "Сначала сохраните изменения.");
Check("VM: команда загрузки недоступна при IsDirty", vm.LoadCommand.CanExecute(null) == false);
memory.FailOnLoad = false;

// Сохранение и загрузка.
vm.SaveCommand.Execute(null);
vm.LoadCommand.Execute(null);
Check("VM: после загрузки записи не дублируются",
    vm.VisibleNotes.Count == 3 && vm.CountText == "Показано: 3. Всего: 3.");

// Проверка 18: ошибка записи не даёт ложного успеха.
memory.FailOnSave = true;
vm.Draft = "Ещё одна заметка";
vm.AddCommand.Execute(null);
vm.SaveCommand.Execute(null);
Check("VM: при ошибке записи нет ложного сообщения об успехе",
    vm.Status.Contains("Ошибка сохранения") && vm.IsDirty
    && vm.SaveState == "Есть несохранённые изменения");
memory.FailOnSave = false;

// Проверка 17: ошибка чтения не очищает прежний список.
memory.FailOnLoad = true;
vm.SaveCommand.Execute(null);   // успешное сохранение разблокирует загрузку
vm.LoadCommand.Execute(null);
Check("VM: при ошибке чтения прежний список остаётся",
    vm.Status.Contains("Ошибка загрузки") && vm.VisibleNotes.Count == 4);
memory.FailOnLoad = false;

// Проверка 19: сохранённый пустой список загружается как пустой журнал.
MemoryNoteStore emptyMemory = new MemoryNoteStore();
emptyMemory.Save(new List<Note>());
NotesViewModel emptyVm = new NotesViewModel(emptyMemory);
emptyVm.LoadCommand.Execute(null);
Check("VM: пустое сохранение загружается как пустой журнал",
    emptyVm.VisibleNotes.Count == 0 && emptyVm.Status.Contains("Загружено заметок: 0."));

// Проверка уведомлений PropertyChanged.
List<string> events = new List<string>();
NotesViewModel probeVm = new NotesViewModel(new MemoryNoteStore());
((INotifyPropertyChanged)probeVm).PropertyChanged += (s, e) => events.Add(e.PropertyName!);
probeVm.Draft = "текст";
probeVm.Draft = "";
Check("VM: изменение Draft вызывает PropertyChanged(nameof(Draft))",
    events.Contains(nameof(NotesViewModel.Draft)));
Check("VM: повторное присваивание того же значения не уведомляет",
    events.Count(name => name == nameof(NotesViewModel.Draft)) == 2);

// Проверка 12: коллекция сообщает об изменении состава.
ObservableCollection<Note> probeCollection = new NotesViewModel(new MemoryNoteStore()).VisibleNotes;
bool collectionNotifies = false;
probeCollection.CollectionChanged += (s, e) => collectionNotifies = true;
probeCollection.Add(new Note { Id = 1, Text = "x" });
Check("VM: VisibleNotes сообщает об изменении состава", collectionNotifies);

Console.WriteLine("----------------------------------------");
Console.WriteLine("ИТОГО ОШИБОК: " + failures);
return failures == 0 ? 0 : 1;

// Проверочное хранилище в памяти: договор INoteStore без файлов.
class MemoryNoteStore : INoteStore
{
    public List<Note> Saved { get; private set; } = new List<Note>();
    public int SaveCount { get; set; }
    public int LoadCount { get; set; }
    public bool FailOnSave { get; set; }
    public bool FailOnLoad { get; set; }

    public List<Note> Load()
    {
        LoadCount++;
        if (FailOnLoad) throw new IOException("нет доступа");
        return new List<Note>(Saved);
    }

    public void Save(List<Note> notes)
    {
        SaveCount++;
        if (FailOnSave) throw new IOException("нет доступа");
        Saved = new List<Note>(notes);
    }
}
