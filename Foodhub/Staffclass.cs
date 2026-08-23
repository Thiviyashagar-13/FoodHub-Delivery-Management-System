using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Foodhub
{
    internal class Staffclass
    {
        private TextBox SIDtextBox, SnametextBox, susernametextBox, spasstextBox;
        private ComboBox SAdFKcomboBox;
        private DataGridView staffdataGridView;

        public Staffclass(TextBox sid, TextBox sname, TextBox username, TextBox password,
                          ComboBox adminId, DataGridView dgv)
        {
            SIDtextBox = sid;
            SnametextBox = sname;
            susernametextBox = username;
            spasstextBox = password;
            SAdFKcomboBox = adminId;
            staffdataGridView = dgv;
        }

        public void LoadAdminCombo()
        {
            Commonclass.LoadComboBox("SELECT AdminID, AdminName FROM Admin", SAdFKcomboBox, "AdminID", "AdminName");
        }

        public void LoadGrid()
        {
            string sql =
                "SELECT s.S_ID, s.S_Name, s.Username, s.Password, s.Admin_FK, a.AdminName " +
                "FROM Staff s " +
                "INNER JOIN Admin a ON s.Admin_FK = a.AdminID";

            Commonclass.loadGridView(sql, staffdataGridView);
        }

        private bool IsEmpty()
        {
            if (SnametextBox.Text == "" || susernametextBox.Text == "" || spasstextBox.Text == "" ||
                SAdFKcomboBox.SelectedValue == null)
            {
                MessageBox.Show("Please fill all fields!");
                return true;
            }
            return false;
        }

        public void Save()
        {
            if (IsEmpty()) return;

            string sql =
                "INSERT INTO Staff(S_Name,Username,Password,Admin_FK) VALUES(" +
                "'" + SnametextBox.Text + "'," +
                "'" + susernametextBox.Text + "'," +
                "'" + spasstextBox.Text + "'," +
                "" + SAdFKcomboBox.SelectedValue + ")";

            Commonclass.Save(sql);
            LoadGrid();
            Clear();
        }

        public void Update()
        {
            if (SIDtextBox.Text == "")
            {
                MessageBox.Show("Select a staff from the table first!");
                return;
            }

            if (IsEmpty()) return;

            string sql =
                "UPDATE Staff SET " +
                "S_Name='" + SnametextBox.Text + "', " +
                "Username='" + susernametextBox.Text + "', " +
                "Password='" + spasstextBox.Text + "', " +
                "Admin_FK=" + SAdFKcomboBox.SelectedValue + " " +
                "WHERE S_ID=" + SIDtextBox.Text;

            Commonclass.update(sql);
            LoadGrid();
            Clear();
        }

        public void Delete()
        {
            if (SIDtextBox.Text == "")
            {
                MessageBox.Show("Select a staff from the table first!");
                return;
            }

            string sql =
                "DELETE FROM St_Attendance WHERE S_FK=" + SIDtextBox.Text + ";" +
                "DELETE FROM Orders WHERE S_FK=" + SIDtextBox.Text + ";" +
                "DELETE FROM Staff WHERE S_ID=" + SIDtextBox.Text + ";";

            Commonclass.Delete(sql);
            LoadGrid();
            Clear();
        }

        public void Clear()
        {
            SIDtextBox.Text = "";
            SnametextBox.Text = "";
            susernametextBox.Text = "";
            spasstextBox.Text = "";

            if (SAdFKcomboBox.Items.Count > 0)
                SAdFKcomboBox.SelectedIndex = 0;
        }

        public void FillToBoxes(DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = staffdataGridView.Rows[e.RowIndex];

            SIDtextBox.Text = row.Cells["S_ID"].Value.ToString();
            SnametextBox.Text = row.Cells["S_Name"].Value.ToString();
            susernametextBox.Text = row.Cells["Username"].Value.ToString();
            spasstextBox.Text = row.Cells["Password"].Value.ToString();

            SAdFKcomboBox.SelectedValue = row.Cells["Admin_FK"].Value;
        }
    }
}
