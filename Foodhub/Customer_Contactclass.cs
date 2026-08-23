using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Foodhub
{
    internal class Customer_Contactclass
    {
        private TextBox ContactIDtextBox, ContactNotextBox;
        private ComboBox CIDcomboBox;
        private DataGridView Customer_ContactdataGridView;

        public Customer_Contactclass(TextBox contactIdBox, ComboBox cIdBox, TextBox contactNoBox, DataGridView dgv)
        {
            ContactIDtextBox = contactIdBox;
            CIDcomboBox = cIdBox;
            ContactNotextBox = contactNoBox;
            Customer_ContactdataGridView = dgv;
        }

        public void LoadCustomerIDs()
        {
            string sql = "SELECT C_ID, C_Name FROM Customer";
            Commonclass.LoadComboBox(sql, CIDcomboBox, "C_ID", "C_Name");
            CIDcomboBox.SelectedIndex = -1; 
        }

        public void LoadGrid()
        {
            string sql =
                "SELECT cc.Contact_ID, cc.C_FK, c.C_Name, cc.Contact_No " +
                "FROM Customer_Contact cc " +
                "INNER JOIN Customer c ON cc.C_FK = c.C_ID";

            Commonclass.loadGridView(sql, Customer_ContactdataGridView);
        }

        public void Save()
        {
            if (CIDcomboBox.SelectedIndex == -1 || ContactNotextBox.Text == "")
            {
                MessageBox.Show("Please select Customer and enter Contact Number!");
                return;
            }

            string sql =
                "INSERT INTO Customer_Contact(Contact_No, C_FK) VALUES(" +
                "'" + ContactNotextBox.Text + "', " +
                CIDcomboBox.SelectedValue + ");";

            Commonclass.Save(sql);
            LoadGrid();
            Clear();
        }

        public void Update()
        {
            if (ContactIDtextBox.Text == "")
            {
                MessageBox.Show("Select a row from the table first!");
                return;
            }

            if (CIDcomboBox.SelectedIndex == -1 || ContactNotextBox.Text == "")
            {
                MessageBox.Show("Please select Customer and enter Contact Number!");
                return;
            }

            string sql =
                "UPDATE Customer_Contact SET " +
                "Contact_No='" + ContactNotextBox.Text + "', " +
                "C_FK=" + CIDcomboBox.SelectedValue + " " +
                "WHERE Contact_ID=" + ContactIDtextBox.Text + ";";

            Commonclass.update(sql);
            LoadGrid();
            Clear();
        }

        public void Delete()
        {
            if (ContactIDtextBox.Text == "")
            {
                MessageBox.Show("Select a row from the table first!");
                return;
            }

            string sql = "DELETE FROM Customer_Contact WHERE Contact_ID=" + ContactIDtextBox.Text + ";";

            Commonclass.Delete(sql);
            LoadGrid();
            Clear();
        }

        public void Clear()
        {
            ContactIDtextBox.Text = "";
            ContactNotextBox.Text = "";
            CIDcomboBox.SelectedIndex = -1;
        }

        public void FillToBoxes(DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = Customer_ContactdataGridView.Rows[e.RowIndex];

            ContactIDtextBox.Text = row.Cells["Contact_ID"].Value.ToString();
            ContactNotextBox.Text = row.Cells["Contact_No"].Value.ToString();

            CIDcomboBox.SelectedValue = row.Cells["C_FK"].Value;
        }
    }
}
