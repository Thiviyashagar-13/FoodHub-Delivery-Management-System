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
    public partial class St_Attendance : Form
    {
        St_Attendanceclass stAtt;

        public St_Attendance()
        {
            InitializeComponent();
        }

        private void St_Attendance_Load(object sender, EventArgs e)
        {
            stAtt = new St_Attendanceclass(
                St_AttFKcomboBox,
                S_AttIDtextBox,
                DatedateTimePicker,
                InTimedateTimePicker,
                OutTimedateTimePicker,
                St_AttdataGridView
            );

            stAtt.LoadStaffCombo();
            stAtt.LoadGrid();
        }

        private void Savebtn_Click(object sender, EventArgs e)
        {
            stAtt.Save();
        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            stAtt.Update();
        }

        private void Deletebtn_Click(object sender, EventArgs e)
        {
            stAtt.Delete();
        }

        private void Clearbtn_Click(object sender, EventArgs e)
        {
            stAtt.Clear();
        }

        private void St_AttdataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            stAtt.FillToBoxes(e);
        }
    }
}
