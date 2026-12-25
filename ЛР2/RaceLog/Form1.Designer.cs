namespace RaceLog;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        source = new System.Windows.Forms.BindingSource(components);
        lblDriver = new System.Windows.Forms.Label();
        txtDriver = new System.Windows.Forms.TextBox();
        lblCar = new System.Windows.Forms.Label();
        cmbCar = new System.Windows.Forms.ComboBox();
        lblTrack = new System.Windows.Forms.Label();
        cmbTrack = new System.Windows.Forms.ComboBox();
        lblSeconds = new System.Windows.Forms.Label();
        txtSeconds = new System.Windows.Forms.TextBox();
        lblSearch = new System.Windows.Forms.Label();
        txtSearch = new System.Windows.Forms.TextBox();
        lblTrackFilter = new System.Windows.Forms.Label();
        cmbTrackFilter = new System.Windows.Forms.ComboBox();
        btnFilter = new System.Windows.Forms.Button();
        btnResetFilter = new System.Windows.Forms.Button();
        gridResults = new System.Windows.Forms.DataGridView();
        colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colDriver = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colCar = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colTrack = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colLapSeconds = new System.Windows.Forms.DataGridViewTextBoxColumn();
        btnAdd = new System.Windows.Forms.Button();
        btnUpdate = new System.Windows.Forms.Button();
        btnDelete = new System.Windows.Forms.Button();
        btnClear = new System.Windows.Forms.Button();
        btnReload = new System.Windows.Forms.Button();
        btnSaveJson = new System.Windows.Forms.Button();
        btnLoadJson = new System.Windows.Forms.Button();
        btnSaveXml = new System.Windows.Forms.Button();
        btnLoadXml = new System.Windows.Forms.Button();
        lblStatus = new System.Windows.Forms.Label();
        lblStorage = new System.Windows.Forms.Label();
        ((System.ComponentModel.ISupportInitialize)source).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridResults).BeginInit();
        SuspendLayout();
        //
        // lblDriver
        //
        lblDriver.AutoSize = true;
        lblDriver.Location = new System.Drawing.Point(24, 32);
        lblDriver.Name = "lblDriver";
        lblDriver.Size = new System.Drawing.Size(49, 20);
        lblDriver.TabIndex = 20;
        lblDriver.Text = "Пилот:";
        //
        // txtDriver
        //
        txtDriver.Location = new System.Drawing.Point(24, 58);
        txtDriver.Name = "txtDriver";
        txtDriver.Size = new System.Drawing.Size(220, 26);
        txtDriver.TabIndex = 0;
        //
        // lblCar
        //
        lblCar.AutoSize = true;
        lblCar.Location = new System.Drawing.Point(264, 32);
        lblCar.Name = "lblCar";
        lblCar.Size = new System.Drawing.Size(94, 20);
        lblCar.TabIndex = 21;
        lblCar.Text = "Автомобиль:";
        //
        // cmbCar
        //
        cmbCar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbCar.FormattingEnabled = true;
        cmbCar.Items.AddRange(new object[] { "Street", "Sport", "Prototype" });
        cmbCar.Location = new System.Drawing.Point(264, 58);
        cmbCar.Name = "cmbCar";
        cmbCar.Size = new System.Drawing.Size(150, 28);
        cmbCar.TabIndex = 1;
        //
        // lblTrack
        //
        lblTrack.AutoSize = true;
        lblTrack.Location = new System.Drawing.Point(434, 32);
        lblTrack.Name = "lblTrack";
        lblTrack.Size = new System.Drawing.Size(65, 20);
        lblTrack.TabIndex = 22;
        lblTrack.Text = "Трасса:";
        //
        // cmbTrack
        //
        cmbTrack.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbTrack.FormattingEnabled = true;
        cmbTrack.Items.AddRange(new object[] { "Учебный овал", "Городское кольцо", "Спринт" });
        cmbTrack.Location = new System.Drawing.Point(434, 58);
        cmbTrack.Name = "cmbTrack";
        cmbTrack.Size = new System.Drawing.Size(190, 28);
        cmbTrack.TabIndex = 2;
        //
        // lblSeconds
        //
        lblSeconds.AutoSize = true;
        lblSeconds.Location = new System.Drawing.Point(644, 32);
        lblSeconds.Name = "lblSeconds";
        lblSeconds.Size = new System.Drawing.Size(66, 20);
        lblSeconds.TabIndex = 23;
        lblSeconds.Text = "Время, с:";
        //
        // txtSeconds
        //
        txtSeconds.Location = new System.Drawing.Point(644, 58);
        txtSeconds.Name = "txtSeconds";
        txtSeconds.Size = new System.Drawing.Size(90, 26);
        txtSeconds.TabIndex = 3;
        //
        // lblSearch
        //
        lblSearch.AutoSize = true;
        lblSearch.Location = new System.Drawing.Point(24, 109);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new System.Drawing.Size(120, 20);
        lblSearch.TabIndex = 24;
        lblSearch.Text = "Поиск по пилоту:";
        //
        // txtSearch
        //
        txtSearch.Location = new System.Drawing.Point(170, 104);
        txtSearch.Name = "txtSearch";
        txtSearch.Size = new System.Drawing.Size(210, 26);
        txtSearch.TabIndex = 4;
        //
        // lblTrackFilter
        //
        lblTrackFilter.AutoSize = true;
        lblTrackFilter.Location = new System.Drawing.Point(400, 109);
        lblTrackFilter.Name = "lblTrackFilter";
        lblTrackFilter.Size = new System.Drawing.Size(49, 20);
        lblTrackFilter.TabIndex = 25;
        lblTrackFilter.Text = "Трасса:";
        //
        // cmbTrackFilter
        //
        cmbTrackFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbTrackFilter.FormattingEnabled = true;
        cmbTrackFilter.Items.AddRange(new object[] { "Все трассы", "Учебный овал", "Городское кольцо", "Спринт" });
        cmbTrackFilter.Location = new System.Drawing.Point(455, 104);
        cmbTrackFilter.Name = "cmbTrackFilter";
        cmbTrackFilter.Size = new System.Drawing.Size(190, 28);
        cmbTrackFilter.TabIndex = 5;
        //
        // btnFilter
        //
        btnFilter.Location = new System.Drawing.Point(665, 101);
        btnFilter.Name = "btnFilter";
        btnFilter.Size = new System.Drawing.Size(110, 32);
        btnFilter.TabIndex = 6;
        btnFilter.Text = "Найти";
        btnFilter.UseVisualStyleBackColor = true;
        btnFilter.Click += btnFilter_Click;
        //
        // btnResetFilter
        //
        btnResetFilter.Location = new System.Drawing.Point(785, 101);
        btnResetFilter.Name = "btnResetFilter";
        btnResetFilter.Size = new System.Drawing.Size(190, 32);
        btnResetFilter.TabIndex = 7;
        btnResetFilter.Text = "Сброс поиска";
        btnResetFilter.UseVisualStyleBackColor = true;
        btnResetFilter.Click += btnResetFilter_Click;
        //
        // gridResults
        //
        gridResults.AllowUserToAddRows = false;
        gridResults.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        gridResults.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        gridResults.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colId, colDriver, colCar, colTrack, colLapSeconds });
        gridResults.Location = new System.Drawing.Point(12, 150);
        gridResults.MultiSelect = false;
        gridResults.Name = "gridResults";
        gridResults.ReadOnly = true;
        gridResults.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        gridResults.Size = new System.Drawing.Size(976, 360);
        gridResults.TabIndex = 8;
        gridResults.SelectionChanged += gridResults_SelectionChanged;
        //
        // colId
        //
        colId.DataPropertyName = "Id";
        colId.HeaderText = "Id";
        colId.Name = "colId";
        colId.ReadOnly = true;
        colId.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
        //
        // colDriver
        //
        colDriver.DataPropertyName = "Driver";
        colDriver.HeaderText = "Пилот";
        colDriver.Name = "colDriver";
        colDriver.ReadOnly = true;
        colDriver.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
        //
        // colCar
        //
        colCar.DataPropertyName = "Car";
        colCar.HeaderText = "Автомобиль";
        colCar.Name = "colCar";
        colCar.ReadOnly = true;
        colCar.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
        //
        // colTrack
        //
        colTrack.DataPropertyName = "Track";
        colTrack.HeaderText = "Трасса";
        colTrack.Name = "colTrack";
        colTrack.ReadOnly = true;
        colTrack.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
        //
        // colLapSeconds
        //
        colLapSeconds.DataPropertyName = "LapSeconds";
        colLapSeconds.HeaderText = "Время, с";
        colLapSeconds.Name = "colLapSeconds";
        colLapSeconds.ReadOnly = true;
        colLapSeconds.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
        //
        // btnAdd
        //
        btnAdd.Location = new System.Drawing.Point(12, 518);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new System.Drawing.Size(115, 32);
        btnAdd.TabIndex = 9;
        btnAdd.Text = "Добавить";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        //
        // btnUpdate
        //
        btnUpdate.Location = new System.Drawing.Point(135, 518);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new System.Drawing.Size(165, 32);
        btnUpdate.TabIndex = 10;
        btnUpdate.Text = "Сохранить правку";
        btnUpdate.UseVisualStyleBackColor = true;
        btnUpdate.Click += btnUpdate_Click;
        //
        // btnDelete
        //
        btnDelete.Location = new System.Drawing.Point(308, 518);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new System.Drawing.Size(175, 32);
        btnDelete.TabIndex = 11;
        btnDelete.Text = "Удалить выбранную";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click;
        //
        // btnClear
        //
        btnClear.Location = new System.Drawing.Point(491, 518);
        btnClear.Name = "btnClear";
        btnClear.Size = new System.Drawing.Size(145, 32);
        btnClear.TabIndex = 12;
        btnClear.Text = "Очистить поля";
        btnClear.UseVisualStyleBackColor = true;
        btnClear.Click += btnClear_Click;
        //
        // btnReload
        //
        btnReload.Location = new System.Drawing.Point(644, 518);
        btnReload.Name = "btnReload";
        btnReload.Size = new System.Drawing.Size(115, 32);
        btnReload.TabIndex = 13;
        btnReload.Text = "Обновить";
        btnReload.UseVisualStyleBackColor = true;
        btnReload.Click += btnReload_Click;
        //
        // btnSaveJson
        //
        btnSaveJson.Location = new System.Drawing.Point(12, 556);
        btnSaveJson.Name = "btnSaveJson";
        btnSaveJson.Size = new System.Drawing.Size(115, 32);
        btnSaveJson.TabIndex = 14;
        btnSaveJson.Text = "В JSON";
        btnSaveJson.UseVisualStyleBackColor = true;
        btnSaveJson.Click += btnSaveJson_Click;
        //
        // btnLoadJson
        //
        btnLoadJson.Location = new System.Drawing.Point(135, 556);
        btnLoadJson.Name = "btnLoadJson";
        btnLoadJson.Size = new System.Drawing.Size(115, 32);
        btnLoadJson.TabIndex = 15;
        btnLoadJson.Text = "Из JSON";
        btnLoadJson.UseVisualStyleBackColor = true;
        btnLoadJson.Click += btnLoadJson_Click;
        //
        // btnSaveXml
        //
        btnSaveXml.Location = new System.Drawing.Point(258, 556);
        btnSaveXml.Name = "btnSaveXml";
        btnSaveXml.Size = new System.Drawing.Size(110, 32);
        btnSaveXml.TabIndex = 16;
        btnSaveXml.Text = "В XML";
        btnSaveXml.UseVisualStyleBackColor = true;
        btnSaveXml.Click += btnSaveXml_Click;
        //
        // btnLoadXml
        //
        btnLoadXml.Location = new System.Drawing.Point(376, 556);
        btnLoadXml.Name = "btnLoadXml";
        btnLoadXml.Size = new System.Drawing.Size(110, 32);
        btnLoadXml.TabIndex = 17;
        btnLoadXml.Text = "Из XML";
        btnLoadXml.UseVisualStyleBackColor = true;
        btnLoadXml.Click += btnLoadXml_Click;
        //
        // lblStatus
        //
        lblStatus.AutoSize = false;
        lblStatus.Location = new System.Drawing.Point(12, 598);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new System.Drawing.Size(976, 24);
        lblStatus.TabIndex = 26;
        lblStatus.Text = "";
        //
        // lblStorage
        //
        lblStorage.AutoSize = false;
        lblStorage.Location = new System.Drawing.Point(12, 626);
        lblStorage.Name = "lblStorage";
        lblStorage.Size = new System.Drawing.Size(976, 24);
        lblStorage.TabIndex = 27;
        lblStorage.Text = "";
        //
        // Form1
        //
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        ClientSize = new System.Drawing.Size(1000, 664);
        Controls.Add(lblDriver);
        Controls.Add(txtDriver);
        Controls.Add(lblCar);
        Controls.Add(cmbCar);
        Controls.Add(lblTrack);
        Controls.Add(cmbTrack);
        Controls.Add(lblSeconds);
        Controls.Add(txtSeconds);
        Controls.Add(lblSearch);
        Controls.Add(txtSearch);
        Controls.Add(lblTrackFilter);
        Controls.Add(cmbTrackFilter);
        Controls.Add(btnFilter);
        Controls.Add(btnResetFilter);
        Controls.Add(gridResults);
        Controls.Add(btnAdd);
        Controls.Add(btnUpdate);
        Controls.Add(btnDelete);
        Controls.Add(btnClear);
        Controls.Add(btnReload);
        Controls.Add(btnSaveJson);
        Controls.Add(btnLoadJson);
        Controls.Add(btnSaveXml);
        Controls.Add(btnLoadXml);
        Controls.Add(lblStatus);
        Controls.Add(lblStorage);
        Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        Margin = new System.Windows.Forms.Padding(4);
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Журнал заездов — каталог и база";
        ((System.ComponentModel.ISupportInitialize)source).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridResults).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private System.Windows.Forms.BindingSource source;
    private System.Windows.Forms.Label lblDriver;
    private System.Windows.Forms.TextBox txtDriver;
    private System.Windows.Forms.Label lblCar;
    private System.Windows.Forms.ComboBox cmbCar;
    private System.Windows.Forms.Label lblTrack;
    private System.Windows.Forms.ComboBox cmbTrack;
    private System.Windows.Forms.Label lblSeconds;
    private System.Windows.Forms.TextBox txtSeconds;
    private System.Windows.Forms.Label lblSearch;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.Label lblTrackFilter;
    private System.Windows.Forms.ComboBox cmbTrackFilter;
    private System.Windows.Forms.Button btnFilter;
    private System.Windows.Forms.Button btnResetFilter;
    private System.Windows.Forms.DataGridView gridResults;
    private System.Windows.Forms.DataGridViewTextBoxColumn colId;
    private System.Windows.Forms.DataGridViewTextBoxColumn colDriver;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCar;
    private System.Windows.Forms.DataGridViewTextBoxColumn colTrack;
    private System.Windows.Forms.DataGridViewTextBoxColumn colLapSeconds;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnUpdate;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.Button btnClear;
    private System.Windows.Forms.Button btnReload;
    private System.Windows.Forms.Button btnSaveJson;
    private System.Windows.Forms.Button btnLoadJson;
    private System.Windows.Forms.Button btnSaveXml;
    private System.Windows.Forms.Button btnLoadXml;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.Label lblStorage;
}
