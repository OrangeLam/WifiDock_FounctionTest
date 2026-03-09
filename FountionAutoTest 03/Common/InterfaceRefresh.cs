using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FountionAutoTest.Common
{
    public class InterfaceRefresh
    {
        public delegate void Action<T>(T source);

        public enum InterfaceControl
        {
            Button,
            Label,
            ListBox,
            ProgressBar,
            TextBox,
            RichTextBox
        }

        public static void ControlUpdate(Control c, string content)
        {
            if (c.InvokeRequired)
                c.Invoke((EventHandler)delegate
                {
                    c.Text = content;
                });
            else
                c.Text = content;
        }

        public static void Invoke<T>(T source, Action<T> action) where T : Control
        {
            try
            {
                if (!source.InvokeRequired)
                    action(source);
                else
                    source.Invoke(new Action(() => action(source)));
            }
            catch (Exception ex)
            {
                Trace.WriteLine(string.Format("{0}  " + ex.Message, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")));
            }
        }
    }
}
