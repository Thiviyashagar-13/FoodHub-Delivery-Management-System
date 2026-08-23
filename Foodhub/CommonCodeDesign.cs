using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Foodhub
{
    internal class CommonCodeDesign
    {
        public void ShutdownForm()
        {
            Application.Exit();
        }
        public void MinimizeActiveForm(Form formName)
        {
            formName.WindowState = FormWindowState.Minimized;
        }
        public void EmbedFormIntoPanel(Form formName, Panel panelName)
        {
            panelName.Controls.Clear();

            formName.TopLevel = false;
            formName.AutoScroll = true;
            panelName.Controls.Add(formName);
            formName.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            formName.Dock = DockStyle.Fill;
            formName.Show();
        }
    }
}
