using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Spy.Classes.Files;

namespace Spy.Classes.Interface
{
    internal class Settings
    {
        public static int DelayAProc {  get; set; }
        public static List<string> BannedProcesses { get; set; }
        public static List<string> BannedWords { get; set; }
        public static string path;
        static Settings()
        {
            path = @"..\..\..\Files\settings.json";
            DelayAProc = 50;
            BannedWords = new List<string>();
            BannedProcesses = new List<string>();
            try
            {
                List<List<string>> cell = FileReader.LoadListFromJson<List<string>>(path);
                BannedProcesses = cell[0];
                BannedWords = cell[1];
            }
            catch
            {
                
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
                    SaveSettings();
                }
                else
                {
                    Classes.Interface.Settings.BannedProcesses.Remove(item.SubItems[0].Text);
                    SaveSettings();
                }
            }
        }
        public static void SaveSettings()
        {
            List<List<string>> cell = new List<List<string>>();
            cell.Add(BannedProcesses);
            cell.Add(BannedWords);
            FileWriter.SaveListToJson(cell, path);
        }

        public static string CheckForBanWord(string input)
        {
            if (string.IsNullOrWhiteSpace(input) || BannedWords.Count == 0)
            {
                return input;
            }
            string result = input;

            foreach (var word in BannedWords)
            {
                if (!string.IsNullOrWhiteSpace(word))
                {
                    string pattern = $@"\b{Regex.Escape(word)}\b";
                    result = Regex.Replace(result, pattern, "I ban this word!!!!!", RegexOptions.IgnoreCase);
                }
            }

            return result;
        }
    }
}
