using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Foodhub
{
    internal class St_Attendanceclass
    {
        private ComboBox St_AttFKcomboBox;
        private TextBox S_AttIDtextBox;
        private DateTimePicker DatedateTimePicker, InTimedateTimePicker, OutTimedateTimePicker;
        private DataGridView St_AttdataGridView;

        public St_Attendanceclass(ComboBox staffId, TextBox stAttId,
                                  DateTimePicker date, DateTimePicker inTime, DateTimePicker outTime,
                                  DataGridView dgv)
        {
            St_AttFKcomboBox = staffId;
            S_AttIDtextBox = stAttId;

            DatedateTimePicker = date;
            InTimedateTimePicker = inTime;
            OutTimedateTimePicker = outTime;

            St_AttdataGridView = dgv;
        }

        public void LoadStaffCombo()
        {
            Commonclass.LoadComboBox("SELECT S_ID, S_Name FROM Staff", St_AttFKcomboBox, "S_ID", "S_Name");
        }

        public void LoadGrid()
        {
            string sql =
                "SELECT sa.St_AttenID, sa.Date, sa.InTime, sa.OutTime, sa.S_FK, s.S_Name " +
                "FROM St_Attendance sa " +
                "INNER JOIN Staff s ON sa.S_FK = s.S_ID";

            Commonclass.loadGridView(sql, St_AttdataGridView);
        }

        private bool IsEmpty()
        {
            if (St_AttFKcomboBox.SelectedValue == null)
            {
                MessageBox.Show("Please select Staff!");
                return true;
            }
            return false;
        }

        private bool TimeCheck()
        {
            TimeSpan inT = InTimedateTimePicker.Value.TimeOfDay;
            TimeSpan outT = OutTimedateTimePicker.Value.TimeOfDay;

            if (outT < inT)
            {
                MessageBox.Show("OutTime must be greater than InTime!");
                return false;
            }
            return true;
        }

        public void Save()
        {
            if (IsEmpty()) return;
            if (!TimeCheck()) return;

            string date = DatedateTimePicker.Value.ToString("yyyy-MM-dd");
            string inTime = InTimedateTimePicker.Value.ToString("HH:mm:ss");
            string outTime = OutTimedateTimePicker.Value.ToString("HH:mm:ss");

            string sql =
                "INSERT INTO St_Attendance(Date,InTime,OutTime,S_FK) VALUES(" +
                "'" + date + "','" + inTime + "','" + outTime + "'," + St_AttFKcomboBox.SelectedValue + ")";

            Commonclass.Save(sql);
            LoadGrid();
            Clear();
        }

        public void Update()
        {
            if (S_AttIDtextBox.Text == "")
            {
                MessageBox.Show("Select a record from the table first!");
                return;
            }

            if (IsEmpty()) return;
            if (!TimeCheck()) return;

            string date = DatedateTimePicker.Value.ToString("yyyy-MM-dd");
            string inTime = InTimedateTimePicker.Value.ToString("HH:mm:ss");
            string outTime = OutTimedateTimePicker.Value.ToString("HH:mm:ss");

            string sql =
                "UPDATE St_Attendance SET " +
                "Date='" + date + "', " +
                "InTime='" + inTime + "', " +
                "OutTime='" + outTime + "', " +
                "S_FK=" + St_AttFKcomboBox.SelectedValue + " " +
                "WHERE St_AttenID=" + S_AttIDtextBox.Text;

            Commonclass.update(sql);
            LoadGrid();
            Clear();
        }

        public void Delete()
        {
            if (S_AttIDtextBox.Text == "")
            {
                MessageBox.Show("Select a record from the table first!");
                return;
            }

            string sql = "DELETE FROM St_Attendance WHERE St_AttenID=" + S_AttIDtextBox.Text;

            Commonclass.Delete(sql);
            LoadGrid();
            Clear();
        }

        public void Clear()
        {
            S_AttIDtextBox.Text = "";
            DatedateTimePicker.Value = DateTime.Now;
            InTimedateTimePicker.Value = DateTime.Now;
            OutTimedateTimePicker.Value = DateTime.Now;

            if (St_AttFKcomboBox.Items.Count > 0) St_AttFKcomboBox.SelectedIndex = 0;
        }

        public void FillToBoxes(DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = St_AttdataGridView.Rows[e.RowIndex];

            S_AttIDtextBox.Text = row.Cells["St_AttenID"].Value.ToString();

            if (row.Cells["Date"].Value != null && row.Cells["Date"].Value.ToString() != "")
                DatedateTimePicker.Value = Convert.ToDateTime(row.Cells["Date"].Value);

            if (row.Cells["InTime"].Value != null && row.Cells["InTime"].Value.ToString() != "")
                InTimedateTimePicker.Value = DateTime.Today + TimeSpan.Parse(row.Cells["InTime"].Value.ToString());

            if (row.Cells["OutTime"].Value != null && row.Cells["OutTime"].Value.ToString() != "")
                OutTimedateTimePicker.Value = DateTime.Today + TimeSpan.Parse(row.Cells["OutTime"].Value.ToString());

            St_AttFKcomboBox.SelectedValue = row.Cells["S_FK"].Value;
        }
    }
}
