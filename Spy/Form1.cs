using System.Reflection.Metadata;
using Spy.Classes;
using Spy.Classes.Interface;
using Spy.Classes.Files;
using Spy.Classes.Monitoring;

namespace Spy
{
    public partial class SpyWindo : Form
    {
        private ProcessesMonitoring _aprocess;
        private KeyboardMonitoring _keyMonitoring;
        public SpyWindo()
        {
            InitializeComponent();
            this._aprocess = new ProcessesMonitoring();
            this._keyMonitoring = new KeyboardMonitoring();
            try
            {
                string path = @"..\..\..\Files\processes.json";
                foreach (var item in FileReader.LoadListFromJson<ProcessNote>(path))
                {
                    ListViewWorker.AddElement(ProcessLog, item);
                }
            }
            catch
            {

            }
            try
            {
                string path = @"..\..\..\Files\text.json";
                TextLog.Text = FileReader.LoadListFromJson<string>(path)[0];
            }
            catch
            {
                TextLog.Text = string.Empty;
            }

        }

        private void MainPamel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void processes_Click(object sender, EventArgs e)
        {

            this._aprocess.Active = !this._aprocess.Active;
            this._aprocess.ActiveMonitoring(AProcessList);
            this._aprocess.StatisticsMonitoring(ProcessLog);
            if (this._aprocess.Active)
            {
                processes.BackColor = Color.Green;

            }
            else
            {
                processes.BackColor = Color.Red;

            }
        }

        private void Settings_Click(object sender, EventArgs e)
        {
            MainPamel.Visible = !MainPamel.Visible;
            SettingsPanel.Visible = !SettingsPanel.Visible;
            UpdateBannedVList();

        }

        private void Settings2_Click(object sender, EventArgs e)
        {
            MainPamel.Visible = !MainPamel.Visible;
            SettingsPanel.Visible = !SettingsPanel.Visible;
            AProcessList.Items.Clear();
        }

        private void AProcessList_MouseClick(object sender, MouseEventArgs e)
        {
            ListViewHitTestInfo info = AProcessList.HitTest(e.Location);

            if (info.Item != null && info.SubItem != null)
            {
                int colIndex = info.Item.SubItems.IndexOf(info.SubItem);

                if (colIndex == 2)
                {
                    var item = AProcessList.SelectedItems[0];
                    Classes.Interface.Settings.BanItem(item);
                }
            }
        }

        private void Moderation_Click(object sender, EventArgs e)
        {
            this._aprocess.Moderation = !this._aprocess.Moderation;
            if (this._aprocess.Moderation)
            {
                Moderation.BackColor = Color.Green;
            }
            else
            {
                Moderation.BackColor = Color.Red;
            }
        }

        private void Statistics_Click(object sender, EventArgs e)
        {
            this._aprocess.Statistics = !this._aprocess.Statistics;
            this._aprocess.StatisticsMonitoring(AProcessList);
            if (this._aprocess.Statistics)
            {
                Statistics.BackColor = Color.Green;
            }
            else
            {
                Statistics.BackColor = Color.Red;
            }
        }
        private void ProcessLog_MouseClick(object sender, MouseEventArgs e)
        {
            ListViewHitTestInfo info = ProcessLog.HitTest(e.Location);

            if (info.Item != null && info.SubItem != null)
            {
                int colIndex = info.Item.SubItems.IndexOf(info.SubItem);

                if (colIndex == 2)
                {
                    var item = ProcessLog.SelectedItems[0];
                    Classes.Interface.Settings.BanItem(item);
                }
            }
        }

        private void TextTrack_Click(object sender, EventArgs e)
        {
            this._keyMonitoring.Active = !this._keyMonitoring.Active;
            this._keyMonitoring.Monitoring(TextLog);
            if (this._keyMonitoring.Active)
            {
                TextTrack.BackColor = Color.Green;
            }
            else
            {
                TextTrack.BackColor = Color.Red;
            }
        }

        private void BannedProcesses_MouseClick(object sender, MouseEventArgs e)
        {
            ListViewHitTestInfo info = BannedProcesses.HitTest(e.Location);

            if (info.Item != null && info.SubItem != null)
            {
                int colIndex = info.Item.SubItems.IndexOf(info.SubItem);

                if (colIndex == 2)
                {
                    var item = BannedProcesses.SelectedItems[0];
                    Classes.Interface.Settings.BanItem(item);
                    UpdateBannedVList();
                }
            }
        }


        private void UpdateBannedVList()
        {
            BannedProcesses.Items.Clear();
            foreach (var item in Classes.Interface.Settings.BannedProcesses)
            {

                BannedProcesses.Invoke(new Action(() =>
                {
                    ListViewWorker.AddElement(BannedProcesses, new ProcessNote(item, 0));
                }));

            }
        }

        private void ClearText_Click(object sender, EventArgs e)
        {
            string path = @"..\..\..\Files\text.json";
            FileWriter.ClearJsonFile(path);
            try
            {
                TextLog.Text = FileReader.LoadListFromJson<string>(path)[0];
            }
            catch
            {
                TextLog.Text = string.Empty;
            }
        }

        private void ClearProcessLog_Click(object sender, EventArgs e)
        {
            string path = @"..\..\..\Files\processes.json";
            FileWriter.ClearJsonFile(path);
            ProcessLog.Items.Clear();
        }

        private void ClearSettings_Click(object sender, EventArgs e)
        {
            string path = @"..\..\..\Files\settings.json";
            FileWriter.ClearJsonFile(path);
            try
            {
                Classes.Interface.Settings.BannedProcesses = FileReader.LoadListFromJson<string>(path);
            }
            catch
            {
                Classes.Interface.Settings.BannedProcesses = new List<string>();
            }
            UpdateBannedVList();
        }

        private void Updatelog_Click(object sender, EventArgs e)
        {
            List<ProcessNote> newNots = new List<ProcessNote>();
            foreach (ListViewItem item in ProcessLog.Items)
            {
                string name = ((ProcessNote)(item.Tag)).Name;
                int id = ((ProcessNote)(item.Tag)).Id;
                DateTime time = ((ProcessNote)(item.Tag)).StartTime;
                newNots.Add(new ProcessNote(name, id, time));
            }
            ProcessLog.Items.Clear();
            newNots.Reverse();
            string path = @"..\..\..\Files\processes.json";
            FileWriter.ClearJsonFile(path);
            FileWriter.SaveListToJson(newNots, path);
            foreach (var item in newNots)
            {
                ListViewWorker.AddElement(ProcessLog, item);
            }

        }
    }
}
