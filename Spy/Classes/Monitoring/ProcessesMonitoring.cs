using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Spy.Classes.Interface;
using System.Management;
using Spy.Classes.Files;

namespace Spy.Classes.Monitoring
{
    internal class ProcessesMonitoring
    {
        public bool Active {  get; set; }
        public bool Moderation {  get; set; }
        public bool Statistics { get; set; }
        private ManagementEventWatcher watcher;
        public ProcessesMonitoring()
        {
            this.Active = false;
            this.Moderation = false;
            this.watcher = new ManagementEventWatcher(new WqlEventQuery("SELECT * FROM Win32_ProcessStartTrace"));
        }
        public void ActiveMonitoring(ListView lv)
        {
            Task.Run(() =>
            {
                
                while (this.Active)
                {
                    var searcher = new ManagementObjectSearcher("SELECT Name, ProcessId, ExecutablePath, CreationDate FROM Win32_Process");
                    var processes = searcher.Get().Cast<ManagementObject>()
                                    .Select(p => new
                                    {
                                        Name = p["Name"]?.ToString(),
                                        Id = Convert.ToInt32(p["ProcessId"])

                                    })
                                    .OrderBy(p => p.Name)
                                    .ToList();
                    lv.Invoke(new Action(() =>
                    {

                        var existingPIDs = lv.Items.Cast<ListViewItem>().Select(i => int.Parse(i.SubItems[1].Text)).ToList();

                        // Add new processes
                        foreach (var proc in processes)
                        {
                            var note = new ProcessNote(proc.Name, proc.Id);
                            if ((note.IsBann && this.Moderation) && !this.Statistics)
                            {
                                Process.GetProcessById(note.Id).Kill();
                            }
                            else if (!existingPIDs.Contains(proc.Id))
                            {
                                ListViewWorker.AddElement(lv, note);
                            }
                        }

                        //Delete processes
                        foreach (var item in lv.Items.Cast<ListViewItem>().ToList())
                        {
                            if (!processes.Any(p => p.Id.ToString() == item.SubItems[1].Text))
                            {
                                lv.Items.Remove(item);
                            }
                        }
                    }));

                    

                    Task.Delay(Settings.DelayAProc).Wait();
                }
                lv.Items.Clear();
            });
        }

        public void StatisticsMonitoring(ListView lv)
        {

            watcher.EventArrived += (s, e) =>
            {
                string name = e.NewEvent["ProcessName"].ToString();
                int id = Convert.ToInt32(e.NewEvent["ProcessID"]);
                var note = new ProcessNote(name, id, DateTime.Now);
                
                if(this.Moderation && note.IsBann)
                {
                    Process.GetProcessById(id).Kill();
                }
                lv.Invoke(new Action(() =>
                {
                    ListViewWorker.AddElement(lv, note);
                    
                }));
                string path = @"..\..\..\Files\processes.json";
                FileWriter.AddItemToJson(note, path);
            };
            
            if (this.Active && this.Statistics)
            {
                watcher.Start();
            }
            else
            {
                watcher.Stop();
            }
        }


    }
}
