using System.Windows.Input;

namespace PilotNotes.Core;

/// <summary>
/// Команда ICommand поверх Action и Func&lt;bool&gt;.
/// Логики заметок здесь нет: выполняет переданное действие
/// и спрашивает, разрешено ли оно сейчас. Refresh заставляет
/// кнопку заново проверить условие.
/// </summary>
public class RelayCommand : ICommand
{
    private readonly Action execute;
    private readonly Func<bool> canExecute;

    public RelayCommand(Action execute, Func<bool>? canExecute = null)
    {
        this.execute = execute;
        this.canExecute = canExecute ?? (() => true);
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter)
    {
        return canExecute();
    }

    public void Execute(object? parameter)
    {
        execute();
    }

    /// <summary>Сообщает кнопкам, что доступность команды изменилась.</summary>
    public void Refresh()
    {
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
