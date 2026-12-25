namespace RaceLog;

internal static class Program
{
    [STAThread]
    private static int Main()
    {
        try
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
            return 0;
        }
        catch (Exception error)
        {
            MessageBox.Show(error.ToString(), "RaceLog — ошибка запуска",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
    }
}
