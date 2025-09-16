
namespace Spy
{
    partial class SpyWindo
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
            MainPamel = new Panel();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            ProcessLog = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            TextLog = new RichTextBox();
            Moderation = new Button();
            Statistics = new Button();
            AProcessList = new ListView();
            ProcessName = new ColumnHeader();
            ProcessId = new ColumnHeader();
            ProcessBanned = new ColumnHeader();
            Settings = new Button();
            TextTrack = new Button();
            processes = new Button();
            SettingsPanel = new Panel();
            SaveWord = new Button();
            WordInput = new TextBox();
            BannedWordList = new ListView();
            columnHeader8 = new ColumnHeader();
            Updatelog = new Button();
            ClearSettings = new Button();
            ClearProcessLog = new Button();
            ClearText = new Button();
            textBox4 = new TextBox();
            BannedProcesses = new ListView();
            columnHeader3 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            columnHeader7 = new ColumnHeader();
            Settings2 = new Button();
            MainPamel.SuspendLayout();
            SettingsPanel.SuspendLayout();
            SuspendLayout();
            // 
            // MainPamel
            // 
            MainPamel.Controls.Add(textBox3);
            MainPamel.Controls.Add(textBox2);
            MainPamel.Controls.Add(textBox1);
            MainPamel.Controls.Add(ProcessLog);
            MainPamel.Controls.Add(TextLog);
            MainPamel.Controls.Add(Moderation);
            MainPamel.Controls.Add(Statistics);
            MainPamel.Controls.Add(AProcessList);
            MainPamel.Controls.Add(Settings);
            MainPamel.Controls.Add(TextTrack);
            MainPamel.Controls.Add(processes);
            MainPamel.Dock = DockStyle.Fill;
            MainPamel.Location = new Point(0, 0);
            MainPamel.Name = "MainPamel";
            MainPamel.Size = new Size(800, 450);
            MainPamel.TabIndex = 0;
            MainPamel.Paint += MainPamel_Paint;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(274, 0);
            textBox3.Name = "textBox3";
            textBox3.ReadOnly = true;
            textBox3.Size = new Size(526, 27);
            textBox3.TabIndex = 9;
            textBox3.Text = "Active processes";
            textBox3.TextAlign = HorizontalAlignment.Center;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(274, 239);
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(526, 27);
            textBox2.TabIndex = 8;
            textBox2.Text = "Process statistics";
            textBox2.TextAlign = HorizontalAlignment.Center;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(0, 239);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(268, 27);
            textBox1.TabIndex = 7;
            textBox1.Text = "Text";
            textBox1.TextAlign = HorizontalAlignment.Center;
            // 
            // ProcessLog
            // 
            ProcessLog.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader4, columnHeader5 });
            ProcessLog.FullRowSelect = true;
            ProcessLog.GridLines = true;
            ProcessLog.Location = new Point(274, 266);
            ProcessLog.Name = "ProcessLog";
            ProcessLog.Size = new Size(526, 184);
            ProcessLog.TabIndex = 6;
            ProcessLog.UseCompatibleStateImageBehavior = false;
            ProcessLog.View = View.Details;
            ProcessLog.MouseClick += ProcessLog_MouseClick;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Name";
            columnHeader1.Width = 200;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "ID";
            columnHeader2.Width = 75;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Banned";
            columnHeader4.Width = 75;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "Time";
            columnHeader5.Width = 150;
            // 
            // TextLog
            // 
            TextLog.Font = new Font("Segoe UI", 9F);
            TextLog.Location = new Point(0, 266);
            TextLog.Name = "TextLog";
            TextLog.Size = new Size(268, 184);
            TextLog.TabIndex = 5;
            TextLog.Text = "";
            // 
            // Moderation
            // 
            Moderation.BackColor = Color.Red;
            Moderation.Location = new Point(137, 59);
            Moderation.Name = "Moderation";
            Moderation.Size = new Size(131, 56);
            Moderation.TabIndex = 4;
            Moderation.Text = "Moderation";
            Moderation.UseVisualStyleBackColor = false;
            Moderation.Click += Moderation_Click;
            // 
            // Statistics
            // 
            Statistics.BackColor = Color.Red;
            Statistics.Location = new Point(0, 59);
            Statistics.Name = "Statistics";
            Statistics.Size = new Size(131, 56);
            Statistics.TabIndex = 3;
            Statistics.Text = "Statistics";
            Statistics.UseVisualStyleBackColor = false;
            Statistics.Click += Statistics_Click;
            // 
            // AProcessList
            // 
            AProcessList.Columns.AddRange(new ColumnHeader[] { ProcessName, ProcessId, ProcessBanned });
            AProcessList.FullRowSelect = true;
            AProcessList.GridLines = true;
            AProcessList.Location = new Point(274, 28);
            AProcessList.Name = "AProcessList";
            AProcessList.Size = new Size(525, 205);
            AProcessList.TabIndex = 2;
            AProcessList.UseCompatibleStateImageBehavior = false;
            AProcessList.View = View.Details;
            AProcessList.MouseClick += AProcessList_MouseClick;
            // 
            // ProcessName
            // 
            ProcessName.Text = "Name";
            ProcessName.Width = 200;
            // 
            // ProcessId
            // 
            ProcessId.Text = "ID";
            ProcessId.Width = 75;
            // 
            // ProcessBanned
            // 
            ProcessBanned.Text = "Banned";
            ProcessBanned.Width = 225;
            // 
            // Settings
            // 
            Settings.Location = new Point(0, 180);
            Settings.Name = "Settings";
            Settings.Size = new Size(267, 53);
            Settings.TabIndex = 1;
            Settings.Text = "Settings";
            Settings.UseVisualStyleBackColor = true;
            Settings.Click += Settings_Click;
            // 
            // TextTrack
            // 
            TextTrack.BackColor = Color.Red;
            TextTrack.Font = new Font("Segoe UI", 9F);
            TextTrack.Location = new Point(0, 121);
            TextTrack.Name = "TextTrack";
            TextTrack.Size = new Size(267, 53);
            TextTrack.TabIndex = 1;
            TextTrack.Text = "Track text";
            TextTrack.UseVisualStyleBackColor = false;
            TextTrack.Click += TextTrack_Click;
            // 
            // processes
            // 
            processes.BackColor = Color.Red;
            processes.Location = new Point(0, 0);
            processes.Name = "processes";
            processes.Size = new Size(267, 53);
            processes.TabIndex = 0;
            processes.Text = "Track processes";
            processes.UseVisualStyleBackColor = false;
            processes.Click += processes_Click;
            // 
            // SettingsPanel
            // 
            SettingsPanel.BackColor = SystemColors.Control;
            SettingsPanel.Controls.Add(SaveWord);
            SettingsPanel.Controls.Add(WordInput);
            SettingsPanel.Controls.Add(BannedWordList);
            SettingsPanel.Controls.Add(Updatelog);
            SettingsPanel.Controls.Add(ClearSettings);
            SettingsPanel.Controls.Add(ClearProcessLog);
            SettingsPanel.Controls.Add(ClearText);
            SettingsPanel.Controls.Add(textBox4);
            SettingsPanel.Controls.Add(BannedProcesses);
            SettingsPanel.Controls.Add(Settings2);
            SettingsPanel.Dock = DockStyle.Fill;
            SettingsPanel.Location = new Point(0, 0);
            SettingsPanel.Name = "SettingsPanel";
            SettingsPanel.Size = new Size(800, 450);
            SettingsPanel.TabIndex = 1;
            SettingsPanel.Visible = false;
            // 
            // SaveWord
            // 
            SaveWord.Location = new Point(375, 402);
            SaveWord.Name = "SaveWord";
            SaveWord.Size = new Size(116, 27);
            SaveWord.TabIndex = 9;
            SaveWord.Text = "Add Banned word";
            SaveWord.UseVisualStyleBackColor = true;
            SaveWord.Click += SaveWord_Click;
            // 
            // WordInput
            // 
            WordInput.Location = new Point(497, 402);
            WordInput.Name = "WordInput";
            WordInput.Size = new Size(303, 27);
            WordInput.TabIndex = 8;
            // 
            // BannedWordList
            // 
            BannedWordList.Columns.AddRange(new ColumnHeader[] { columnHeader8 });
            BannedWordList.FullRowSelect = true;
            BannedWordList.GridLines = true;
            BannedWordList.Location = new Point(375, 215);
            BannedWordList.Name = "BannedWordList";
            BannedWordList.Size = new Size(425, 181);
            BannedWordList.TabIndex = 7;
            BannedWordList.UseCompatibleStateImageBehavior = false;
            BannedWordList.View = View.Details;
            BannedWordList.SelectedIndexChanged += BannedWordList_SelectedIndexChanged;
            // 
            // columnHeader8
            // 
            columnHeader8.Text = "Banned Words";
            columnHeader8.Width = 350;
            // 
            // Updatelog
            // 
            Updatelog.Location = new Point(12, 249);
            Updatelog.Name = "Updatelog";
            Updatelog.Size = new Size(196, 54);
            Updatelog.TabIndex = 6;
            Updatelog.Text = "Update log";
            Updatelog.UseVisualStyleBackColor = true;
            Updatelog.Click += Updatelog_Click;
            // 
            // ClearSettings
            // 
            ClearSettings.Location = new Point(12, 189);
            ClearSettings.Name = "ClearSettings";
            ClearSettings.Size = new Size(196, 54);
            ClearSettings.TabIndex = 5;
            ClearSettings.Text = "Clear settings";
            ClearSettings.UseVisualStyleBackColor = true;
            ClearSettings.Click += ClearSettings_Click;
            // 
            // ClearProcessLog
            // 
            ClearProcessLog.Location = new Point(12, 129);
            ClearProcessLog.Name = "ClearProcessLog";
            ClearProcessLog.Size = new Size(196, 54);
            ClearProcessLog.TabIndex = 4;
            ClearProcessLog.Text = "Clear Process Log";
            ClearProcessLog.UseVisualStyleBackColor = true;
            ClearProcessLog.Click += ClearProcessLog_Click;
            // 
            // ClearText
            // 
            ClearText.Location = new Point(10, 69);
            ClearText.Name = "ClearText";
            ClearText.Size = new Size(196, 54);
            ClearText.TabIndex = 3;
            ClearText.Text = "Clear Text";
            ClearText.UseVisualStyleBackColor = true;
            ClearText.Click += ClearText_Click;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(375, 3);
            textBox4.Name = "textBox4";
            textBox4.ReadOnly = true;
            textBox4.Size = new Size(425, 27);
            textBox4.TabIndex = 2;
            textBox4.Text = "Banned Processes";
            textBox4.TextAlign = HorizontalAlignment.Center;
            // 
            // BannedProcesses
            // 
            BannedProcesses.Columns.AddRange(new ColumnHeader[] { columnHeader3, columnHeader6, columnHeader7 });
            BannedProcesses.FullRowSelect = true;
            BannedProcesses.GridLines = true;
            BannedProcesses.Location = new Point(375, 28);
            BannedProcesses.Name = "BannedProcesses";
            BannedProcesses.Size = new Size(425, 181);
            BannedProcesses.TabIndex = 1;
            BannedProcesses.UseCompatibleStateImageBehavior = false;
            BannedProcesses.View = View.Details;
            BannedProcesses.MouseClick += BannedProcesses_MouseClick;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Name";
            columnHeader3.Width = 200;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "ID";
            columnHeader6.Width = 75;
            // 
            // columnHeader7
            // 
            columnHeader7.Text = "Banned";
            columnHeader7.Width = 125;
            // 
            // Settings2
            // 
            Settings2.Location = new Point(10, 9);
            Settings2.Name = "Settings2";
            Settings2.Size = new Size(196, 54);
            Settings2.TabIndex = 0;
            Settings2.Text = "Settings";
            Settings2.UseVisualStyleBackColor = true;
            Settings2.Click += Settings2_Click;
            // 
            // SpyWindo
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(800, 450);
            Controls.Add(SettingsPanel);
            Controls.Add(MainPamel);
            Name = "SpyWindo";
            Text = "Spy";
            MainPamel.ResumeLayout(false);
            MainPamel.PerformLayout();
            SettingsPanel.ResumeLayout(false);
            SettingsPanel.PerformLayout();
            ResumeLayout(false);
        }








        #endregion

        private Panel MainPamel;
        private Button processes;
        private Button TextTrack;
        private ListView AProcessList;
        private Button Settings;
        private Button Moderation;
        private Button Statistics;
        private RichTextBox TextLog;
        private TextBox textBox2;
        private TextBox textBox1;
        private ListView ProcessLog;
        private TextBox textBox3;
        private ColumnHeader ProcessName;
        private ColumnHeader ProcessId;
        private ColumnHeader ProcessBanned;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private Panel SettingsPanel;
        private Button Settings2;
        private TextBox textBox4;
        private ListView BannedProcesses;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader6;
        private ColumnHeader columnHeader7;
        private Button ClearSettings;
        private Button ClearProcessLog;
        private Button ClearText;
        private Button Updatelog;
        private ListView BannedWordList;
        private ColumnHeader columnHeader8;
        private Button SaveWord;
        private TextBox WordInput;
    }
}
