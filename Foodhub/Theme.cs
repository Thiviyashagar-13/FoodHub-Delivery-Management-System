using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Foodhub
{
    public partial class Theme : Form
    {
        Themeclass theme;

        public Theme()
        {
            InitializeComponent();
        }

        private void Theme_Load(object sender, EventArgs e)
        {
            theme = new Themeclass(
                themeIDtextBox,
                colourtextBox,
                ThemedataGridView
            );

            theme.LoadGrid();
        }

        private void Savebtn_Click(object sender, EventArgs e)
        {
            theme.Save();
        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            theme.Update();
        }

        private void Deletebtn_Click(object sender, EventArgs e)
        {
            theme.Delete();
        }

        private void Clearbtn_Click(object sender, EventArgs e)
        {
            theme.Clear();
        }

        private void ThemedataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            theme.FillToBoxes(e);
        }
    }
}
