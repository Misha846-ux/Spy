using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spy.Classes.Interface
{
    internal class RTextBoxWorker
    {
        public static void AddText(RichTextBox rtb, string text)
        {
            rtb.AppendText(text);
            rtb.ScrollToCaret(); 
        }
    }
}
