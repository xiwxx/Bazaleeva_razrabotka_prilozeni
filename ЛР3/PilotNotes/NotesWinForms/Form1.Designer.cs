namespace NotesWinForms;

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
        lblDraft = new System.Windows.Forms.Label();
        txtDraft = new System.Windows.Forms.TextBox();
        btnAdd = new System.Windows.Forms.Button();
        lblQuery = new System.Windows.Forms.Label();
        txtQuery = new System.Windows.Forms.TextBox();
        btnSearch = new System.Windows.Forms.Button();
        btnReset = new System.Windows.Forms.Button();
        lstNotes = new System.Windows.Forms.ListBox();
        btnDelete = new System.Windows.Forms.Button();
        btnSave = new System.Windows.Forms.Button();
        btnLoad = new System.Windows.Forms.Button();
        lblCount = new System.Windows.Forms.Label();
        lblSaveState = new System.Windows.Forms.Label();
        lblStatus = new System.Windows.Forms.Label();
        lblPath = new System.Windows.Forms.Label();
        SuspendLayout();
        //
        // lblDraft
        //
        lblDraft.AutoSize = true;
        lblDraft.Location = new System.Drawing.Point(24, 30);
        lblDraft.Name = "lblDraft";
        lblDraft.Size = new System.Drawing.Size(119, 20);
        lblDraft.TabIndex = 20;
        lblDraft.Text = "Новая заметка:";
        //
        // txtDraft
        //
        txtDraft.Location = new System.Drawing.Point(24, 56);
        txtDraft.Name = "txtDraft";
        txtDraft.Size = new System.Drawing.Size(520, 26);
        txtDraft.TabIndex = 0;
        txtDraft.TextChanged += txtDraft_TextChanged;
        //
        // btnAdd
        //
        btnAdd.Location = new System.Drawing.Point(560, 53);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new System.Drawing.Size(120, 32);
        btnAdd.TabIndex = 1;
        btnAdd.Text = "Добавить";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        //
        // lblQuery
        //
        lblQuery.AutoSize = true;
        lblQuery.Location = new System.Drawing.Point(24, 102);
        lblQuery.Name = "lblQuery";
        lblQuery.Size = new System.Drawing.Size(61, 20);
        lblQuery.TabIndex = 21;
        lblQuery.Text = "Поиск:";
        //
        // txtQuery
        //
        txtQuery.Location = new System.Drawing.Point(24, 128);
        txtQuery.Name = "txtQuery";
        txtQuery.Size = new System.Drawing.Size(400, 26);
        txtQuery.TabIndex = 2;
        //
        // btnSearch
        //
        btnSearch.Location = new System.Drawing.Point(440, 125);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new System.Drawing.Size(110, 32);
        btnSearch.TabIndex = 3;
        btnSearch.Text = "Найти";
        btnSearch.UseVisualStyleBackColor = true;
        btnSearch.Click += btnSearch_Click;
        //
        // btnReset
        //
        btnReset.Location = new System.Drawing.Point(560, 125);
        btnReset.Name = "btnReset";
        btnReset.Size = new System.Drawing.Size(120, 32);
        btnReset.TabIndex = 4;
        btnReset.Text = "Сброс поиска";
        btnReset.UseVisualStyleBackColor = true;
        btnReset.Click += btnReset_Click;
        //
        // lstNotes
        //
        lstNotes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        lstNotes.IntegralHeight = false;
        lstNotes.ItemHeight = 20;
        lstNotes.Location = new System.Drawing.Point(24, 180);
        lstNotes.Name = "lstNotes";
        lstNotes.SelectionMode = System.Windows.Forms.SelectionMode.One;
        lstNotes.Size = new System.Drawing.Size(752, 280);
        lstNotes.TabIndex = 5;
        lstNotes.SelectedIndexChanged += lstNotes_SelectedIndexChanged;
        //
        // btnDelete
        //
        btnDelete.Location = new System.Drawing.Point(24, 480);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new System.Drawing.Size(170, 32);
        btnDelete.TabIndex = 6;
        btnDelete.Text = "Удалить выбранную";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click;
        //
        // btnSave
        //
        btnSave.Location = new System.Drawing.Point(204, 480);
        btnSave.Name = "btnSave";
        btnSave.Size = new System.Drawing.Size(130, 32);
        btnSave.TabIndex = 7;
        btnSave.Text = "Сохранить";
        btnSave.UseVisualStyleBackColor = true;
        btnSave.Click += btnSave_Click;
        //
        // btnLoad
        //
        btnLoad.Location = new System.Drawing.Point(344, 480);
        btnLoad.Name = "btnLoad";
        btnLoad.Size = new System.Drawing.Size(130, 32);
        btnLoad.TabIndex = 8;
        btnLoad.Text = "Загрузить";
        btnLoad.UseVisualStyleBackColor = true;
        btnLoad.Click += btnLoad_Click;
        //
        // lblCount
        //
        lblCount.AutoSize = true;
        lblCount.Location = new System.Drawing.Point(24, 528);
        lblCount.Name = "lblCount";
        lblCount.Size = new System.Drawing.Size(0, 20);
        lblCount.TabIndex = 22;
        //
        // lblSaveState
        //
        lblSaveState.AutoSize = true;
        lblSaveState.Location = new System.Drawing.Point(24, 554);
        lblSaveState.Name = "lblSaveState";
        lblSaveState.Size = new System.Drawing.Size(0, 20);
        lblSaveState.TabIndex = 23;
        //
        // lblStatus
        //
        lblStatus.AutoSize = true;
        lblStatus.Location = new System.Drawing.Point(24, 580);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new System.Drawing.Size(0, 20);
        lblStatus.TabIndex = 24;
        //
        // lblPath
        //
        lblPath.AutoSize = true;
        lblPath.ForeColor = System.Drawing.SystemColors.GrayText;
        lblPath.Location = new System.Drawing.Point(24, 610);
        lblPath.Name = "lblPath";
        lblPath.Size = new System.Drawing.Size(0, 20);
        lblPath.TabIndex = 25;
        //
        // Form1
        //
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        ClientSize = new System.Drawing.Size(800, 648);
        Controls.Add(lblDraft);
        Controls.Add(txtDraft);
        Controls.Add(btnAdd);
        Controls.Add(lblQuery);
        Controls.Add(txtQuery);
        Controls.Add(btnSearch);
        Controls.Add(btnReset);
        Controls.Add(lstNotes);
        Controls.Add(btnDelete);
        Controls.Add(btnSave);
        Controls.Add(btnLoad);
        Controls.Add(lblCount);
        Controls.Add(lblSaveState);
        Controls.Add(lblStatus);
        Controls.Add(lblPath);
        Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        Margin = new System.Windows.Forms.Padding(4);
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Заметки пилота — Windows Forms";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblDraft;
    private System.Windows.Forms.TextBox txtDraft;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Label lblQuery;
    private System.Windows.Forms.TextBox txtQuery;
    private System.Windows.Forms.Button btnSearch;
    private System.Windows.Forms.Button btnReset;
    private System.Windows.Forms.ListBox lstNotes;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnLoad;
    private System.Windows.Forms.Label lblCount;
    private System.Windows.Forms.Label lblSaveState;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.Label lblPath;
}
