using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Foodhub
{
    internal class Rid_Attendanceclass
    {
        private ComboBox RIDcomboBox;
        private TextBox Rid_AttIDtextBox;
        private DateTimePicker DatedateTimePicker, InTimedateTimePicker, OutTimedateTimePicker;
        private DataGridView Rid_AttdataGridView;

        public Rid_Attendanceclass(ComboBox riderId, TextBox ridAttId,
                                   DateTimePicker date, DateTimePicker inTime, DateTimePicker outTime,
                                   DataGridView dgv)
        {
            RIDcomboBox = riderId;
            Rid_AttIDtextBox = ridAttId;

            DatedateTimePicker = date;
            InTimedateTimePicker = inTime;
            OutTimedateTimePicker = outTime;

            Rid_AttdataGridView = dgv;
        }

        public void LoadRiderCombo()
        {
            Commonclass.LoadComboBox("SELECT Reg_No, F_Name FROM Rider", RIDcomboBox, "Reg_No", "F_Name");
        }

        public void LoadGrid()
        {
            string sql =
                "SELECT ra.Rid_AttenID, ra.Date, ra.InTime, ra.OutTime, ra.R_FK, r.F_Name " +
                "FROM Rid_Attendance ra " +
                "INNER JOIN Rider r ON ra.R_FK = r.Reg_No";

            Commonclass.loadGridView(sql, Rid_AttdataGridView);
        }

        private bool IsEmpty()
        {
            if (RIDcomboBox.SelectedValue == null)
            {
                MessageBox.Show("Please select Rider!");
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
                "INSERT INTO Rid_Attendance(Date,InTime,OutTime,R_FK) VALUES(" +
                "'" + date + "','" + inTime + "','" + outTime + "'," + RIDcomboBox.SelectedValue + ")";

            Commonclass.Save(sql);
            LoadGrid();
            Clear();
        }

        public void Update()
        {
            if (Rid_AttIDtextBox.Text == "")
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
                "UPDATE Rid_Attendance SET " +
                "Date='" + date + "', " +
                "InTime='" + inTime + "', " +
                "OutTime='" + outTime + "', " +
                "R_FK=" + RIDcomboBox.SelectedValue + " " +
                "WHERE Rid_AttenID=" + Rid_AttIDtextBox.Text;

            Commonclass.update(sql);
            LoadGrid();
            Clear();
        }

        public void Delete()
        {
            if (Rid_AttIDtextBox.Text == "")
            {
                MessageBox.Show("Select a record from the table first!");
                return;
            }

            string sql = "DELETE FROM Rid_Attendance WHERE Rid_AttenID=" + Rid_AttIDtextBox.Text;

            Commonclass.Delete(sql);
            LoadGrid();
            Clear();
        }

        public void Clear()
        {
            Rid_AttIDtextBox.Text = "";
            DatedateTimePicker.Value = DateTime.Now;
            InTimedateTimePicker.Value = DateTime.Now;
            OutTimedateTimePicker.Value = DateTime.Now;

            if (RIDcomboBox.Items.Count > 0) RIDcomboBox.SelectedIndex = 0;
        }

        public void FillToBoxes(DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = Rid_AttdataGridView.Rows[e.RowIndex];

            Rid_AttIDtextBox.Text = row.Cells["Rid_AttenID"].Value.ToString();

            if (row.Cells["Date"].Value != null && row.Cells["Date"].Value.ToString() != "")
                DatedateTimePicker.Value = Convert.ToDateTime(row.Cells["Date"].Value);

            if (row.Cells["InTime"].Value != null && row.Cells["InTime"].Value.ToString() != "")
                InTimedateTimePicker.Value = DateTime.Today + TimeSpan.Parse(row.Cells["InTime"].Value.ToString());

            if (row.Cells["OutTime"].Value != null && row.Cells["OutTime"].Value.ToString() != "")
                OutTimedateTimePicker.Value = DateTime.Today + TimeSpan.Parse(row.Cells["OutTime"].Value.ToString());

            RIDcomboBox.SelectedValue = row.Cells["R_FK"].Value;
        }
    }
}
