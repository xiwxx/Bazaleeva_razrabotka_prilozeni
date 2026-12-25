#nullable enable

using System.ComponentModel;

namespace RaceLog;

partial class Form1
{
    private IContainer? components;

    private TableLayoutPanel rootLayout = null!;
    private TableLayoutPanel sourceRow = null!;
    private Label lblSource = null!;
    private TextBox txtSource = null!;
    private Button btnChoose = null!;

    private FlowLayoutPanel commands = null!;
    private Button btnLoad = null!;
    private Button btnExport = null!;
    private Button btnCancel = null!;
    private CheckBox chkSlow = null!;

    private FlowLayoutPanel filters = null!;
    private Label lblTrack = null!;
    private ComboBox cmbTrack = null!;
    private Button btnFilter = null!;
    private Label lblCount = null!;

    private BindingSource source = null!;
    private DataGridView gridResults = null!;
    private DataGridViewTextBoxColumn colId = null!;
    private DataGridViewTextBoxColumn colDriver = null!;
    private DataGridViewTextBoxColumn colCar = null!;
    private DataGridViewTextBoxColumn colTrack = null!;
    private DataGridViewTextBoxColumn colLapSeconds = null!;

    private ProgressBar bar = null!;
    private Label lblStatus = null!;
    private Label lblTime = null!;
    private FlowLayoutPanel feedback = null!;
    private Button btnPing = null!;
    private Label lblPing = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        DataGridViewCellStyle alternatingRows = new DataGridViewCellStyle();
        components = new Container();
        rootLayout = new TableLayoutPanel();
        sourceRow = new TableLayoutPanel();
        lblSource = new Label();
        txtSource = new TextBox();
        btnChoose = new Button();
        commands = new FlowLayoutPanel();
        btnLoad = new Button();
        btnExport = new Button();
        btnCancel = new Button();
        chkSlow = new CheckBox();
        filters = new FlowLayoutPanel();
        lblTrack = new Label();
        cmbTrack = new ComboBox();
        btnFilter = new Button();
        lblCount = new Label();
        source = new BindingSource(components);
        gridResults = new DataGridView();
        colId = new DataGridViewTextBoxColumn();
        colDriver = new DataGridViewTextBoxColumn();
        colCar = new DataGridViewTextBoxColumn();
        colTrack = new DataGridViewTextBoxColumn();
        colLapSeconds = new DataGridViewTextBoxColumn();
        bar = new ProgressBar();
        lblStatus = new Label();
        lblTime = new Label();
        feedback = new FlowLayoutPanel();
        btnPing = new Button();
        lblPing = new Label();

        ((ISupportInitialize)source).BeginInit();
        ((ISupportInitialize)gridResults).BeginInit();
        rootLayout.SuspendLayout();
        sourceRow.SuspendLayout();
        commands.SuspendLayout();
        filters.SuspendLayout();
        feedback.SuspendLayout();
        SuspendLayout();

        rootLayout.Name = "rootLayout";
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Padding = new Padding(16, 12, 16, 12);
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.RowCount = 8;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rootLayout.SizeChanged += LayoutSizeChanged;

        sourceRow.Name = "sourceRow";
        sourceRow.AutoSize = true;
        sourceRow.Dock = DockStyle.Fill;
        sourceRow.ColumnCount = 2;
        sourceRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        sourceRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        sourceRow.RowCount = 2;
        sourceRow.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sourceRow.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        lblSource.Name = "lblSource";
        lblSource.Text = "Файл журнала SQLite";
        lblSource.AutoSize = true;
        txtSource.Name = "txtSource";
        txtSource.AccessibleName = "Путь к базе SQLite";
        txtSource.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtSource.Margin = new Padding(3, 3, 8, 3);
        btnChoose.Name = "btnChoose";
        btnChoose.Text = "Выбрать базу…";
        btnChoose.AutoSize = true;
        btnChoose.MinimumSize = new Size(116, 30);
        btnChoose.Click += ChooseClicked;
        sourceRow.Controls.Add(lblSource, 0, 0);
        sourceRow.Controls.Add(txtSource, 0, 1);
        sourceRow.Controls.Add(btnChoose, 1, 1);

        commands.Name = "commands";
        commands.AutoSize = true;
        commands.Dock = DockStyle.Fill;
        btnLoad.Name = "btnLoad";
        btnLoad.Text = "Загрузить";
        btnLoad.AutoSize = true;
        btnLoad.MinimumSize = new Size(100, 30);
        btnLoad.Click += LoadClicked;
        btnExport.Name = "btnExport";
        btnExport.Text = "Экспорт JSON…";
        btnExport.AutoSize = true;
        btnExport.MinimumSize = new Size(124, 30);
        btnExport.Click += ExportClicked;
        btnCancel.Name = "btnCancel";
        btnCancel.Text = "Отмена";
        btnCancel.AutoSize = true;
        btnCancel.MinimumSize = new Size(88, 30);
        btnCancel.Enabled = false;
        btnCancel.Click += CancelClicked;
        chkSlow.Name = "chkSlow";
        chkSlow.Text = "Учебная задержка";
        chkSlow.AutoSize = true;
        chkSlow.Anchor = AnchorStyles.Left;
        chkSlow.Margin = new Padding(12, 3, 3, 3);
        commands.Controls.AddRange(new Control[] { btnLoad, btnExport, btnCancel, chkSlow });

        filters.Name = "filters";
        filters.AutoSize = true;
        filters.Dock = DockStyle.Fill;
        lblTrack.Name = "lblTrack";
        lblTrack.Text = "Трасса";
        lblTrack.AutoSize = true;
        lblTrack.Anchor = AnchorStyles.Left;
        cmbTrack.Name = "cmbTrack";
        cmbTrack.AccessibleName = "Фильтр по трассе";
        cmbTrack.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTrack.Anchor = AnchorStyles.Left;
        cmbTrack.Width = 178;
        btnFilter.Name = "btnFilter";
        btnFilter.Text = "Показать";
        btnFilter.AutoSize = true;
        btnFilter.MinimumSize = new Size(88, 29);
        btnFilter.Click += FilterClicked;
        lblCount.Name = "lblCount";
        lblCount.Text = "Показано: 0   Всего: 0";
        lblCount.AutoSize = true;
        lblCount.Anchor = AnchorStyles.Left;
        lblCount.Margin = new Padding(12, 3, 3, 3);
        filters.Controls.AddRange(new Control[] { lblTrack, cmbTrack, btnFilter, lblCount });

        gridResults.Name = "gridResults";
        gridResults.AccessibleName = "Таблица заездов";
        gridResults.Dock = DockStyle.Fill;
        gridResults.ReadOnly = true;
        gridResults.AllowUserToAddRows = false;
        gridResults.AllowUserToDeleteRows = false;
        gridResults.MultiSelect = false;
        gridResults.RowHeadersVisible = false;
        gridResults.BackgroundColor = SystemColors.Window;
        gridResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        alternatingRows.BackColor = Color.FromArgb(245, 248, 252);
        gridResults.AlternatingRowsDefaultCellStyle = alternatingRows;
        colId.Name = "colId";
        colId.DataPropertyName = "Id";
        colId.HeaderText = "Id";
        colId.FillWeight = 42F;
        colId.SortMode = DataGridViewColumnSortMode.NotSortable;
        colDriver.Name = "colDriver";
        colDriver.DataPropertyName = "Driver";
        colDriver.HeaderText = "Пилот";
        colDriver.FillWeight = 110F;
        colDriver.SortMode = DataGridViewColumnSortMode.NotSortable;
        colCar.Name = "colCar";
        colCar.DataPropertyName = "Car";
        colCar.HeaderText = "Автомобиль";
        colCar.FillWeight = 112F;
        colCar.SortMode = DataGridViewColumnSortMode.NotSortable;
        colTrack.Name = "colTrack";
        colTrack.DataPropertyName = "Track";
        colTrack.HeaderText = "Трасса";
        colTrack.FillWeight = 150F;
        colTrack.SortMode = DataGridViewColumnSortMode.NotSortable;
        colLapSeconds.Name = "colLapSeconds";
        colLapSeconds.DataPropertyName = "LapSeconds";
        colLapSeconds.HeaderText = "Время, с";
        colLapSeconds.FillWeight = 76F;
        colLapSeconds.SortMode = DataGridViewColumnSortMode.NotSortable;
        gridResults.Columns.AddRange(new DataGridViewColumn[] { colId, colDriver, colCar, colTrack, colLapSeconds });
        gridResults.DataSource = source;

        bar.Name = "bar";
        bar.AccessibleName = "Ход операции";
        bar.Dock = DockStyle.Fill;
        bar.Height = 15;
        bar.Minimum = 0;
        bar.Maximum = 100;
        bar.Style = ProgressBarStyle.Continuous;
        bar.MarqueeAnimationSpeed = 30;
        bar.Margin = new Padding(3, 7, 3, 5);
        lblStatus.Name = "lblStatus";
        lblStatus.AccessibleName = "Состояние операции";
        lblStatus.Text = "Готово к загрузке.";
        lblStatus.AutoSize = true;
        lblTime.Name = "lblTime";
        lblTime.AccessibleName = "Время и режим задержки";
        lblTime.Text = "Время: —";
        lblTime.AutoSize = true;

        feedback.Name = "feedback";
        feedback.AutoSize = true;
        feedback.Dock = DockStyle.Fill;
        btnPing.Name = "btnPing";
        btnPing.Text = "Проверить отклик";
        btnPing.AutoSize = true;
        btnPing.MinimumSize = new Size(139, 30);
        btnPing.Click += PingClicked;
        lblPing.Name = "lblPing";
        lblPing.Text = "Нажатий: 0";
        lblPing.AutoSize = true;
        lblPing.Anchor = AnchorStyles.Left;
        feedback.Controls.AddRange(new Control[] { btnPing, lblPing });

        rootLayout.Controls.Add(sourceRow, 0, 0);
        rootLayout.Controls.Add(commands, 0, 1);
        rootLayout.Controls.Add(filters, 0, 2);
        rootLayout.Controls.Add(gridResults, 0, 3);
        rootLayout.Controls.Add(bar, 0, 4);
        rootLayout.Controls.Add(lblStatus, 0, 5);
        rootLayout.Controls.Add(lblTime, 0, 6);
        rootLayout.Controls.Add(feedback, 0, 7);

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(940, 620);
        Controls.Add(rootLayout);
        MinimumSize = new Size(700, 460);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "RaceLog — журнал заездов · ЛР 4";
        FormClosing += MainFormClosing;
        Shown += FormShown;

        ((ISupportInitialize)source).EndInit();
        ((ISupportInitialize)gridResults).EndInit();
        sourceRow.ResumeLayout(false);
        sourceRow.PerformLayout();
        commands.ResumeLayout(false);
        commands.PerformLayout();
        filters.ResumeLayout(false);
        filters.PerformLayout();
        feedback.ResumeLayout(false);
        feedback.PerformLayout();
        rootLayout.ResumeLayout(false);
        rootLayout.PerformLayout();
        ResumeLayout(false);
    }
}
