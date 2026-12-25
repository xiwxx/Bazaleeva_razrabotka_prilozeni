namespace RaceLog;

public partial class Form1 : Form
{
    // Учебный круг: от половины минуты до десяти минут.
    private const int MinLapSeconds = 30;
    private const int MaxLapSeconds = 600;

    public Form1()
    {
        InitializeComponent();

        // Первые варианты выпадающих списков.
        cmbCar.SelectedIndex = 0;
        cmbTrack.SelectedIndex = 0;
    }

    // Кнопка «Добавить»: проверки ввода и добавление записи в список.
    private void btnAdd_Click(object? sender, EventArgs e)
    {
        string driver = txtDriver.Text.Trim();
        if (driver.Length == 0)
        {
            ShowError("Введите имя пилота");
            txtDriver.Focus();
            return;
        }

        if (cmbCar.SelectedIndex < 0 || cmbTrack.SelectedIndex < 0)
        {
            ShowError("Выберите автомобиль и трассу");
            return;
        }

        string timeText = txtTime.Text.Trim();
        bool valid = int.TryParse(timeText, out int seconds);
        if (!valid)
        {
            ShowError("Время должно быть целым числом");
            txtTime.Focus();
            return;
        }

        if (seconds < MinLapSeconds || seconds > MaxLapSeconds)
        {
            ShowError($"Время должно быть от {MinLapSeconds} до {MaxLapSeconds} с");
            txtTime.Focus();
            return;
        }

        string record = $"{driver} | {cmbCar.Text} | {cmbTrack.Text} | {seconds} с";
        lstResults.Items.Add(record);
        ClearInput();
        lblStatus.Text = $"Добавлено. Всего записей: {lstResults.Items.Count}";
    }

    // Кнопка «Удалить выбранную»: удаляет одну выбранную строку списка.
    private void btnDelete_Click(object? sender, EventArgs e)
    {
        int index = lstResults.SelectedIndex;
        if (index < 0)
        {
            ShowError("Сначала выберите запись в списке");
            return;
        }

        lstResults.Items.RemoveAt(index);
        lblStatus.Text = $"Запись удалена. Всего записей: {lstResults.Items.Count}";
    }

    // Кнопка «Очистить поля»: сбрасывает только незавершённый ввод.
    private void btnClear_Click(object? sender, EventArgs e)
    {
        ClearInput();
        lblStatus.Text = "Поля очищены. Результаты сохранены в списке";
    }

    // Очистка текущего ввода без изменения списка результатов.
    private void ClearInput()
    {
        txtDriver.Clear();
        txtTime.Clear();
        cmbCar.SelectedIndex = 0;
        cmbTrack.SelectedIndex = 0;
        txtDriver.Focus();
    }

    // Показ сообщения об ошибке в метке состояния.
    private void ShowError(string message)
    {
        lblStatus.Text = message;
    }
}
