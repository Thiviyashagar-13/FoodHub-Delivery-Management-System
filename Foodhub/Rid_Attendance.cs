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
    public partial class Rid_Attendance : Form
    {
        Rid_Attendanceclass ridAtt;

        public Rid_Attendance()
        {
            InitializeComponent();
        }

        private void Rid_Attendance_Load(object sender, EventArgs e)
        {
            ridAtt = new Rid_Attendanceclass(
                RIDcomboBox,
                Rid_AttIDtextBox,
                DatedateTimePicker,
                InTimedateTimePicker,
                OutTimedateTimePicker,
                Rid_AttdataGridView
            );

            ridAtt.LoadRiderCombo();
            ridAtt.LoadGrid();
        }

        private void Savebtn_Click(object sender, EventArgs e)
        {
            ridAtt.Save();
        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            ridAtt.Update();
        }

        private void Deletebtn_Click(object sender, EventArgs e)
        {
            ridAtt.Delete();
        }

        private void Clearbtn_Click(object sender, EventArgs e)
        {
            ridAtt.Clear();
        }

        private void Rid_AttdataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            ridAtt.FillToBoxes(e);
        }
    }
}
