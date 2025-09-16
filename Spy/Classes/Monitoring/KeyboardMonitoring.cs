using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spy.Classes.Interface;
using Spy.Classes.Files;

namespace Spy.Classes.Monitoring
{
    internal class KeyboardMonitoring
    {
        public bool Active {  get; set; }
        public bool Statistics {  get; set; }
        public KeyboardMonitoring()
        {
            Active = false;
            Statistics = false;
        }

        public void Monitoring(RichTextBox rtb)
        {
            KeyboardHook.CharPressed += (ch) =>
            {
                // Invoke нужен, если событие вызывается из другого потока
                rtb.Invoke((Action)(() =>
                {
                    RTextBoxWorker.AddText(rtb,ch.ToString());
                    rtb.Text = Settings.CheckForBanWord(rtb.Text);

                    //Save
                    string path = @"..\..\..\Files\text.json";
                    List<string> crutch = new List<string>();
                    crutch.Add(rtb.Text);
                    FileWriter.SaveListToJson(crutch, path);
                }));
            };
            if(Active)
            {
                KeyboardHook.Start();
            }
            else
            {
                KeyboardHook.Stop();
            }
        }
    }
}
