using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spy.Classes.Files;

namespace Spy.Classes.Interface
{
    internal class Settings
    {
        public static int DelayAProc {  get; set; }
        public static List<string> BannedProcesses { get; set; }
        public static string path;
        static Settings()
        {
            path = @"..\..\..\Files\settings.json";
            DelayAProc = 50;
            try
            {
                BannedProcesses = FileReader.LoadListFromJson<string>(path);
            }
            catch
            {
                BannedProcesses = new List<string>();
            }
        }

        public static void BanItem(ListViewItem item)
        {
            var result = MessageBox.Show($"Are you sure you want to ban/unban {item.SubItems[0].Text}",
                         "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                ((ProcessNote)(item.Tag)).IsBann = !((ProcessNote)(item.Tag)).IsBann;
                item.SubItems[2].Text = ((ProcessNote)(item.Tag)).IsBann.ToString();
                if (((ProcessNote)(item.Tag)).IsBann)
                {
                    Classes.Interface.Settings.BannedProcesses.Add(item.SubItems[0].Text);
                    FileWriter.SaveListToJson(BannedProcesses, path);
                }
                else
                {
                    Classes.Interface.Settings.BannedProcesses.Remove(item.SubItems[0].Text);
                    FileWriter.SaveListToJson(BannedProcesses, path);
                }
            }
        }
    }
}
