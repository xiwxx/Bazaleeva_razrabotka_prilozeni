namespace DelayDemo;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new DemoForm());
    }
}

internal sealed class DemoForm : Form
{
    private readonly Button start = new() { Name = "start", Text = "Начать", AutoSize = true };
    private readonly Label status = new() { Name = "status", Text = "Готово", AutoSize = true };

    public DemoForm()
    {
        Text = "DelayDemo — ожидание без блокировки";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(450, 110);
        var row = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12) };
        row.Controls.Add(start);
        row.Controls.Add(new TextBox { Width = 180, AccessibleName = "Введите текст во время ожидания" });
        row.Controls.Add(status);
        Controls.Add(row);
        start.Click += StartClicked;
    }

    private async void StartClicked(object? sender, EventArgs e)
    {
        start.Enabled = false;
        status.Text = "Подождите две секунды";
        await Task.Delay(TimeSpan.FromSeconds(2));
        if (IsDisposed) return;

        status.Text = "Ожидание завершено";
        start.Enabled = true;
    }
}
