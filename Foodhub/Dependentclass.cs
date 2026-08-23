using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Foodhub
{
    internal class Dependentclass
    {
        private ComboBox R_IDFKcomboBox;
        private TextBox NametextBox, RelationshiptextBox, Mobile_NotextBox;
        private DateTimePicker DOBdateTimePicker;
        private DataGridView DependentdataGridView;

        private string oldName = "";
        private int oldRiderId = 0;

        public Dependentclass(ComboBox riderId, TextBox name, TextBox relation,
                              DateTimePicker dob, TextBox mobile, DataGridView dgv)
        {
            R_IDFKcomboBox = riderId;
            NametextBox = name;
            RelationshiptextBox = relation;
            DOBdateTimePicker = dob;
            Mobile_NotextBox = mobile;
            DependentdataGridView = dgv;
        }

        public void LoadRiderCombo()
        {
            Commonclass.LoadComboBox("SELECT Reg_No, F_Name FROM Rider", R_IDFKcomboBox, "Reg_No", "F_Name");
        }

        public void LoadGrid()
        {
            string sql =
                "SELECT d.R_FK, r.F_Name, d.Name, d.Relationship, d.DOB, d.Mobile_No " +
                "FROM Dependent d " +
                "INNER JOIN Rider r ON d.R_FK = r.Reg_No";

            Commonclass.loadGridView(sql, DependentdataGridView);
        }

        private bool IsEmpty()
        {
            if (R_IDFKcomboBox.SelectedValue == null ||
                NametextBox.Text == "" || RelationshiptextBox.Text == "" || Mobile_NotextBox.Text == "")
            {
                MessageBox.Show("Please fill all fields!");
                return true;
            }
            return false;
        }

        public void Save()
        {
            if (IsEmpty()) return;

            string dob = DOBdateTimePicker.Value.ToString("yyyy-MM-dd");

            string sql =
                "INSERT INTO Dependent(Name,Relationship,DOB,Mobile_No,R_FK) VALUES(" +
                "'" + NametextBox.Text + "'," +
                "'" + RelationshiptextBox.Text + "'," +
                "'" + dob + "'," +
                "'" + Mobile_NotextBox.Text + "'," +
                "" + R_IDFKcomboBox.SelectedValue + ")";

            Commonclass.Save(sql);
            LoadGrid();
            Clear();
        }

        public void Update()
        {
            if (oldName == "" || oldRiderId == 0)
            {
                MessageBox.Show("Select a dependent from the table first!");
                return;
            }

            if (IsEmpty()) return;

            string dob = DOBdateTimePicker.Value.ToString("yyyy-MM-dd");

            string sql =
                "UPDATE Dependent SET " +
                "Name='" + NametextBox.Text + "', " +
                "Relationship='" + RelationshiptextBox.Text + "', " +
                "DOB='" + dob + "', " +
                "Mobile_No='" + Mobile_NotextBox.Text + "', " +
                "R_FK=" + R_IDFKcomboBox.SelectedValue + " " +
                "WHERE R_FK=" + oldRiderId + " AND Name='" + oldName + "'";

            Commonclass.update(sql);
            LoadGrid();
            Clear();
        }

        public void Delete()
        {
            if (oldName == "" || oldRiderId == 0)
            {
                MessageBox.Show("Select a dependent from the table first!");
                return;
            }

            string sql =
                "DELETE FROM Dependent WHERE R_FK=" + oldRiderId + " AND Name='" + oldName + "'";

            Commonclass.Delete(sql);
            LoadGrid();
            Clear();
        }

        public void Clear()
        {
            NametextBox.Text = "";
            RelationshiptextBox.Text = "";
            Mobile_NotextBox.Text = "";
            DOBdateTimePicker.Value = DateTime.Now;

            if (R_IDFKcomboBox.Items.Count > 0) R_IDFKcomboBox.SelectedIndex = 0;

            oldName = "";
            oldRiderId = 0;
        }

        public void FillToBoxes(DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = DependentdataGridView.Rows[e.RowIndex];

            // store old key
            oldName = row.Cells["Name"].Value.ToString();
            oldRiderId = Convert.ToInt32(row.Cells["R_FK"].Value);

            R_IDFKcomboBox.SelectedValue = row.Cells["R_FK"].Value;
            NametextBox.Text = row.Cells["Name"].Value.ToString();
            RelationshiptextBox.Text = row.Cells["Relationship"].Value.ToString();

            if (row.Cells["DOB"].Value != null && row.Cells["DOB"].Value.ToString() != "")
                DOBdateTimePicker.Value = Convert.ToDateTime(row.Cells["DOB"].Value);

            Mobile_NotextBox.Text = row.Cells["Mobile_No"].Value.ToString();
        }
    }
}
