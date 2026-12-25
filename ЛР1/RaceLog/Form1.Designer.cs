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
        lblDriver = new System.Windows.Forms.Label();
        txtDriver = new System.Windows.Forms.TextBox();
        lblCar = new System.Windows.Forms.Label();
        cmbCar = new System.Windows.Forms.ComboBox();
        lblTrack = new System.Windows.Forms.Label();
        cmbTrack = new System.Windows.Forms.ComboBox();
        lblTime = new System.Windows.Forms.Label();
        txtTime = new System.Windows.Forms.TextBox();
        btnAdd = new System.Windows.Forms.Button();
        btnClear = new System.Windows.Forms.Button();
        lblResults = new System.Windows.Forms.Label();
        lstResults = new System.Windows.Forms.ListBox();
        btnDelete = new System.Windows.Forms.Button();
        lblStatus = new System.Windows.Forms.Label();
        SuspendLayout();
        //
        // lblDriver
        //
        lblDriver.AutoSize = true;
        lblDriver.Location = new System.Drawing.Point(24, 27);
        lblDriver.Name = "lblDriver";
        lblDriver.Size = new System.Drawing.Size(49, 20);
        lblDriver.TabIndex = 8;
        lblDriver.Text = "Пилот:";
        //
        // txtDriver
        //
        txtDriver.Location = new System.Drawing.Point(24, 54);
        txtDriver.Name = "txtDriver";
        txtDriver.Size = new System.Drawing.Size(250, 26);
        txtDriver.TabIndex = 0;
        //
        // lblCar
        //
        lblCar.AutoSize = true;
        lblCar.Location = new System.Drawing.Point(24, 97);
        lblCar.Name = "lblCar";
        lblCar.Size = new System.Drawing.Size(94, 20);
        lblCar.TabIndex = 9;
        lblCar.Text = "Автомобиль:";
        //
        // cmbCar
        //
        cmbCar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbCar.FormattingEnabled = true;
        cmbCar.Items.AddRange(new object[] { "Street", "Sport", "Prototype" });
        cmbCar.Location = new System.Drawing.Point(24, 124);
        cmbCar.Name = "cmbCar";
        cmbCar.Size = new System.Drawing.Size(250, 28);
        cmbCar.TabIndex = 1;
        //
        // lblTrack
        //
        lblTrack.AutoSize = true;
        lblTrack.Location = new System.Drawing.Point(24, 167);
        lblTrack.Name = "lblTrack";
        lblTrack.Size = new System.Drawing.Size(65, 20);
        lblTrack.TabIndex = 10;
        lblTrack.Text = "Трасса:";
        //
        // cmbTrack
        //
        cmbTrack.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbTrack.FormattingEnabled = true;
        cmbTrack.Items.AddRange(new object[] { "Учебный овал", "Городское кольцо", "Спринт" });
        cmbTrack.Location = new System.Drawing.Point(24, 194);
        cmbTrack.Name = "cmbTrack";
        cmbTrack.Size = new System.Drawing.Size(250, 28);
        cmbTrack.TabIndex = 2;
        //
        // lblTime
        //
        lblTime.AutoSize = true;
        lblTime.Location = new System.Drawing.Point(24, 237);
        lblTime.Name = "lblTime";
        lblTime.Size = new System.Drawing.Size(112, 20);
        lblTime.TabIndex = 11;
        lblTime.Text = "Время круга, с:";
        //
        // txtTime
        //
        txtTime.Location = new System.Drawing.Point(24, 264);
        txtTime.Name = "txtTime";
        txtTime.Size = new System.Drawing.Size(250, 26);
        txtTime.TabIndex = 3;
        //
        // btnAdd
        //
        btnAdd.Location = new System.Drawing.Point(24, 310);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new System.Drawing.Size(125, 32);
        btnAdd.TabIndex = 4;
        btnAdd.Text = "Добавить";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        //
        // btnClear
        //
        btnClear.Location = new System.Drawing.Point(155, 310);
        btnClear.Name = "btnClear";
        btnClear.Size = new System.Drawing.Size(130, 32);
        btnClear.TabIndex = 5;
        btnClear.Text = "Очистить поля";
        btnClear.UseVisualStyleBackColor = true;
        btnClear.Click += btnClear_Click;
        //
        // lblResults
        //
        lblResults.AutoSize = true;
        lblResults.Location = new System.Drawing.Point(304, 27);
        lblResults.Name = "lblResults";
        lblResults.Size = new System.Drawing.Size(148, 20);
        lblResults.TabIndex = 12;
        lblResults.Text = "Результаты заездов";
        //
        // lstResults
        //
        lstResults.FormattingEnabled = true;
        lstResults.HorizontalScrollbar = true;
        lstResults.ItemHeight = 20;
        lstResults.Location = new System.Drawing.Point(304, 54);
        lstResults.Name = "lstResults";
        lstResults.SelectionMode = System.Windows.Forms.SelectionMode.One;
        lstResults.Size = new System.Drawing.Size(652, 296);
        lstResults.TabIndex = 6;
        //
        // btnDelete
        //
        btnDelete.Location = new System.Drawing.Point(304, 360);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new System.Drawing.Size(170, 32);
        btnDelete.TabIndex = 7;
        btnDelete.Text = "Удалить выбранную";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click;
        //
        // lblStatus
        //
        lblStatus.AutoSize = false;
        lblStatus.Location = new System.Drawing.Point(24, 434);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new System.Drawing.Size(932, 48);
        lblStatus.TabIndex = 13;
        lblStatus.Text = "Введите имя пилота";
        //
        // Form1
        //
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        AcceptButton = btnAdd;
        ClientSize = new System.Drawing.Size(980, 500);
        Controls.Add(lblDriver);
        Controls.Add(txtDriver);
        Controls.Add(lblCar);
        Controls.Add(cmbCar);
        Controls.Add(lblTrack);
        Controls.Add(cmbTrack);
        Controls.Add(lblTime);
        Controls.Add(txtTime);
        Controls.Add(btnAdd);
        Controls.Add(btnClear);
        Controls.Add(lblResults);
        Controls.Add(lstResults);
        Controls.Add(btnDelete);
        Controls.Add(lblStatus);
        Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        Margin = new System.Windows.Forms.Padding(4);
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Журнал заездов";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblDriver;
    private System.Windows.Forms.TextBox txtDriver;
    private System.Windows.Forms.Label lblCar;
    private System.Windows.Forms.ComboBox cmbCar;
    private System.Windows.Forms.Label lblTrack;
    private System.Windows.Forms.ComboBox cmbTrack;
    private System.Windows.Forms.Label lblTime;
    private System.Windows.Forms.TextBox txtTime;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnClear;
    private System.Windows.Forms.Label lblResults;
    private System.Windows.Forms.ListBox lstResults;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.Label lblStatus;
}
