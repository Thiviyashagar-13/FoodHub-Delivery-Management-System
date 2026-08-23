using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Foodhub
{
    internal class S_Riderclass
    {
        private TextBox RIDtextBox, FnametextBox, MnametextBox, LnametextBox,
                        mobilenotextBox, nictextBox, RaddtextBox,
                        agetextBox, licencenotextBox;

        private DateTimePicker DOBdateTimePicker;
        private ComboBox AdminIDcomboBox;
        private DataGridView RiderdataGridView;

        public S_Riderclass(TextBox rid, TextBox fname, TextBox mname, TextBox lname,
                            TextBox mobile, TextBox nic, TextBox address,
                            DateTimePicker dob, TextBox age, TextBox license,
                            ComboBox adminId, DataGridView dgv)
        {
            RIDtextBox = rid;
            FnametextBox = fname;
            MnametextBox = mname;
            LnametextBox = lname;

            mobilenotextBox = mobile;
            nictextBox = nic;
            RaddtextBox = address;

            DOBdateTimePicker = dob;
            agetextBox = age;
            licencenotextBox = license;

            AdminIDcomboBox = adminId;
            RiderdataGridView = dgv;
        }

        public void LoadAdminCombo()
        {
            Commonclass.LoadComboBox("SELECT AdminID, AdminName FROM Admin", AdminIDcomboBox, "AdminID", "AdminName");
        }

        public void LoadGrid()
        {
            string sql =
                "SELECT Reg_No, F_Name, M_Name, L_Name, Address, Mobile_No, NIC_No, DOB, Age, License_no, Admin_FK " +
                "FROM Rider";

            Commonclass.loadGridView(sql, RiderdataGridView);
        }

        private bool IsEmpty()
        {
            if (FnametextBox.Text == "" || MnametextBox.Text == "" || LnametextBox.Text == "" ||
                mobilenotextBox.Text == "" || nictextBox.Text == "" || RaddtextBox.Text == "" ||
                agetextBox.Text == "" || licencenotextBox.Text == "" || AdminIDcomboBox.SelectedValue == null)
            {
                MessageBox.Show("Please fill all fields!");
                return true;
            }
            return false;
        }

        private bool AgeCheck()
        {
            int a;
            if (!int.TryParse(agetextBox.Text, out a))
            {
                MessageBox.Show("Age must be a number!");
                return false;
            }
            return true;
        }

        public void Save()
        {
            if (IsEmpty()) return;
            if (!AgeCheck()) return;

            string dob = DOBdateTimePicker.Value.ToString("yyyy-MM-dd");

            string sql =
                "INSERT INTO Rider(F_Name,M_Name,L_Name,Address,Mobile_No,NIC_No,DOB,Age,License_no,Admin_FK) VALUES(" +
                "'" + FnametextBox.Text + "'," +
                "'" + MnametextBox.Text + "'," +
                "'" + LnametextBox.Text + "'," +
                "'" + RaddtextBox.Text + "'," +
                "'" + mobilenotextBox.Text + "'," +
                "'" + nictextBox.Text + "'," +
                "'" + dob + "'," +
                "" + agetextBox.Text + "," +
                "'" + licencenotextBox.Text + "'," +
                "" + AdminIDcomboBox.SelectedValue + ")";

            Commonclass.Save(sql);
            LoadGrid();
            Clear();
        }

        public void Update()
        {
            if (RIDtextBox.Text == "")
            {
                MessageBox.Show("Select a rider from the table first!");
                return;
            }

            if (IsEmpty()) return;
            if (!AgeCheck()) return;

            string dob = DOBdateTimePicker.Value.ToString("yyyy-MM-dd");

            string sql =
                "UPDATE Rider SET " +
                "F_Name='" + FnametextBox.Text + "', " +
                "M_Name='" + MnametextBox.Text + "', " +
                "L_Name='" + LnametextBox.Text + "', " +
                "Address='" + RaddtextBox.Text + "', " +
                "Mobile_No='" + mobilenotextBox.Text + "', " +
                "NIC_No='" + nictextBox.Text + "', " +
                "DOB='" + dob + "', " +
                "Age=" + agetextBox.Text + ", " +
                "License_no='" + licencenotextBox.Text + "', " +
                "Admin_FK=" + AdminIDcomboBox.SelectedValue + " " +
                "WHERE Reg_No=" + RIDtextBox.Text;

            Commonclass.update(sql);
            LoadGrid();
            Clear();
        }

        public void Delete()
        {
            if (RIDtextBox.Text == "")
            {
                MessageBox.Show("Select a rider from the table first!");
                return;
            }

            string sql =
                "DELETE FROM Rid_Attendance WHERE R_FK=" + RIDtextBox.Text + ";" +
                "DELETE FROM Dependent WHERE R_FK=" + RIDtextBox.Text + ";" +
                "DELETE FROM Bi_Ri_de WHERE R_FK=" + RIDtextBox.Text + ";" +
                "DELETE FROM Orders WHERE R_FK=" + RIDtextBox.Text + ";" +
                "DELETE FROM Rider WHERE Reg_No=" + RIDtextBox.Text + ";";

            Commonclass.Delete(sql);
            LoadGrid();
            Clear();
        }

        public void Clear()
        {
            RIDtextBox.Text = "";
            FnametextBox.Text = "";
            MnametextBox.Text = "";
            LnametextBox.Text = "";
            mobilenotextBox.Text = "";
            nictextBox.Text = "";
            RaddtextBox.Text = "";
            agetextBox.Text = "";
            licencenotextBox.Text = "";

            DOBdateTimePicker.Value = DateTime.Now;

            if (AdminIDcomboBox.Items.Count > 0)
                AdminIDcomboBox.SelectedIndex = 0;
        }

        public void FillToBoxes(DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = RiderdataGridView.Rows[e.RowIndex];

            RIDtextBox.Text = row.Cells["Reg_No"].Value.ToString();
            FnametextBox.Text = row.Cells["F_Name"].Value.ToString();
            MnametextBox.Text = row.Cells["M_Name"].Value.ToString();
            LnametextBox.Text = row.Cells["L_Name"].Value.ToString();
            RaddtextBox.Text = row.Cells["Address"].Value.ToString();
            mobilenotextBox.Text = row.Cells["Mobile_No"].Value.ToString();
            nictextBox.Text = row.Cells["NIC_No"].Value.ToString();

            if (row.Cells["DOB"].Value != null && row.Cells["DOB"].Value.ToString() != "")
                DOBdateTimePicker.Value = Convert.ToDateTime(row.Cells["DOB"].Value);

            agetextBox.Text = row.Cells["Age"].Value.ToString();
            licencenotextBox.Text = row.Cells["License_no"].Value.ToString();

            AdminIDcomboBox.SelectedValue = row.Cells["Admin_FK"].Value;
        }
    }
}
