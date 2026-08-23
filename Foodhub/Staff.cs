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
    public partial class Staff : Form
    {
        Staffclass staff;

        public Staff()
        {
            InitializeComponent();
        }

        private void Staff_Load(object sender, EventArgs e)
        {
            staff = new Staffclass(
                SIDtextBox,
                SnametextBox,
                susernametextBox,
                spasstextBox,
                SAdFKcomboBox,
                staffdataGridView
            );

            staff.LoadAdminCombo();
            staff.LoadGrid();
        }

        private void Savebtn_Click(object sender, EventArgs e)
        {
            staff.Save();
        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            staff.Update();
        }

        private void Deletebtn_Click(object sender, EventArgs e)
        {
            staff.Delete();
        }

        private void Clearbtn_Click(object sender, EventArgs e)
        {
            staff.Clear();
        }

        private void staffdataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            staff.FillToBoxes(e);
        }
    }
}
