using PilotNotes.Core;

namespace NotesMaui;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        // Хранилище внутри каталога данных приложения.
        // MAUI подставляет свою папку для каждой платформы:
        // на Windows и Android это разные каталоги приложений.
        JsonNoteStore store = new JsonNoteStore(
            Path.Combine(FileSystem.Current.AppDataDirectory, "notes.json"));

        NotesViewModel viewModel = new NotesViewModel(store);
        BindingContext = viewModel;

        // Начальная загрузка выполняется один раз при создании страницы.
        viewModel.LoadCommand.Execute(null);
    }
}
