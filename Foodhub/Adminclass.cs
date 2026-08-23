using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Foodhub
{
    internal class Adminclass
    {
        private TextBox adminidtextBox, adnametextBox, adcontactnotextBox,
                        ademailtextBox, adusernametextBox, adpasswordtextBox;

        private DataGridView AdmindataGridView;

        public Adminclass(TextBox id, TextBox name, TextBox contact, TextBox email,
                          TextBox username, TextBox password, DataGridView dgv)
        {
            adminidtextBox = id;
            adnametextBox = name;
            adcontactnotextBox = contact;
            ademailtextBox = email;
            adusernametextBox = username;
            adpasswordtextBox = password;
            AdmindataGridView = dgv;
        }

        public void LoadGrid()
        {
            string sql = "SELECT AdminID, AdminName, ContactNo, Email, Username, Password FROM Admin";
            Commonclass.loadGridView(sql, AdmindataGridView);
        }

        private bool IsEmpty()
        {
            if (adnametextBox.Text == "" || adcontactnotextBox.Text == "" || ademailtextBox.Text == "" ||
                adusernametextBox.Text == "" || adpasswordtextBox.Text == "")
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
                "INSERT INTO Admin(AdminName,ContactNo,Email,Username,Password) VALUES(" +
                "'" + adnametextBox.Text + "'," +
                "'" + adcontactnotextBox.Text + "'," +
                "'" + ademailtextBox.Text + "'," +
                "'" + adusernametextBox.Text + "'," +
                "'" + adpasswordtextBox.Text + "')";

            Commonclass.Save(sql);
            LoadGrid();
            Clear();
        }

        public void Update()
        {
            if (adminidtextBox.Text == "")
            {
                MessageBox.Show("Select an admin from the table first!");
                return;
            }

            if (IsEmpty()) return;

            string sql =
                "UPDATE Admin SET " +
                "AdminName='" + adnametextBox.Text + "', " +
                "ContactNo='" + adcontactnotextBox.Text + "', " +
                "Email='" + ademailtextBox.Text + "', " +
                "Username='" + adusernametextBox.Text + "', " +
                "Password='" + adpasswordtextBox.Text + "' " +
                "WHERE AdminID=" + adminidtextBox.Text;

            Commonclass.update(sql);
            LoadGrid();
            Clear();
        }

        public void Delete()
        {
            if (adminidtextBox.Text == "")
            {
                MessageBox.Show("Select an admin from the table first!");
                return;
            }

            string sql =
                "DELETE FROM Staff WHERE Admin_FK=" + adminidtextBox.Text + ";" +
                "DELETE FROM Rider WHERE Admin_FK=" + adminidtextBox.Text + ";" +
                "DELETE FROM Admin WHERE AdminID=" + adminidtextBox.Text + ";";

            Commonclass.Delete(sql);
            LoadGrid();
            Clear();
        }

        public void Clear()
        {
            adminidtextBox.Text = "";
            adnametextBox.Text = "";
            adcontactnotextBox.Text = "";
            ademailtextBox.Text = "";
            adusernametextBox.Text = "";
            adpasswordtextBox.Text = "";
        }

        public void FillToBoxes(DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = AdmindataGridView.Rows[e.RowIndex];

            adminidtextBox.Text = row.Cells["AdminID"].Value.ToString();
            adnametextBox.Text = row.Cells["AdminName"].Value.ToString();
            adcontactnotextBox.Text = row.Cells["ContactNo"].Value.ToString();
            ademailtextBox.Text = row.Cells["Email"].Value.ToString();
            adusernametextBox.Text = row.Cells["Username"].Value.ToString();
            adpasswordtextBox.Text = row.Cells["Password"].Value.ToString();
        }
    }
}
