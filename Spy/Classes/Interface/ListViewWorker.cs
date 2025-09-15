using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spy.Classes.Interface
{
    internal class ListViewWorker
    {
        public static void AddElement(ListView obj, ProcessNote note)
        {
            var item = new ListViewItem(note.Name);
            item.SubItems.Add(note.Id.ToString());
            item.SubItems.Add(note.IsBann.ToString());
            item.SubItems.Add(note.StartTime.ToString());
            item.Tag = note;
            obj.Items.Insert(0,item);
        }
    }
}
