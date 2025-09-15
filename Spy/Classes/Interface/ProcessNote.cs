using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spy.Classes.Interface
{
    internal class ProcessNote
    {
        public string Name {  get; set; }
        public int Id {  get; set; }
        public bool IsBann {  get; set; }
        public DateTime StartTime {  get; set; }

        public ProcessNote() { }
        public ProcessNote(string name, int id)
        {
            this.Name = name;
            this.Id = id;
            this.IsBann = false;
            foreach (var item in Settings.BannedProcesses)
            {
                
                if(name == item)
                {
                    this.IsBann = true;
                    break;
                }
            }
            
        }
        public ProcessNote(string name, int id, DateTime startTime): this(name, id)
        {
            this.StartTime = startTime;
        }
    }
}
