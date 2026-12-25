using Avalonia.Controls;
using PilotNotes.Core;

namespace NotesAvalonia;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // Отдельная подпапка хранения Avalonia.
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "PilotNotes.Avalonia");
        Directory.CreateDirectory(folder);
        JsonNoteStore store = new JsonNoteStore(Path.Combine(folder, "notes.json"));

        // В Avalonia источник привязок называется DataContext,
        // в MAUI то же самое называлось BindingContext.
        NotesViewModel viewModel = new NotesViewModel(store);
        DataContext = viewModel;

        // Начальная загрузка выполняется один раз.
        viewModel.LoadCommand.Execute(null);
    }
}
