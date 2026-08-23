using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Foodhub
{
    internal class Customerclass
    {
        private TextBox CIDtextBox, CnametextBox, CNICtextBox, CLocnotextBox, ClanetextBox, CstreettextBox, CcitytextBox;
        private DateTimePicker CDOBdateTimePicker;
        private DataGridView CustomerdataGridView;

        public Customerclass(TextBox id, TextBox name, TextBox nic,
                             DateTimePicker dob, TextBox location, TextBox lane,
                             TextBox street, TextBox city, DataGridView dgv)
        {
            CIDtextBox = id;
            CnametextBox = name;
            CNICtextBox = nic;
            CDOBdateTimePicker = dob;
            CLocnotextBox = location;
            ClanetextBox = lane;
            CstreettextBox = street;
            CcitytextBox = city;
            CustomerdataGridView = dgv;
        }

        public void LoadGrid()
        {
            string sql = "SELECT C_ID, C_Name, NIC_No, DOB, Location_No, Lane, Street, city FROM Customer";
            Commonclass.loadGridView(sql, CustomerdataGridView);
        }

        public void Save()
        {
            if (CnametextBox.Text == "" || CNICtextBox.Text == "" ||
                CLocnotextBox.Text == "" || ClanetextBox.Text == "" ||
                CstreettextBox.Text == "" || CcitytextBox.Text == "")
            {
                MessageBox.Show("Please fill all fields!");
                return;
            }

            string dob = CDOBdateTimePicker.Value.ToString("yyyy-MM-dd");

            string sql =
                "INSERT INTO Customer(C_Name,NIC_No,DOB,Location_No,Lane,Street,city) VALUES " +
                "('" + CnametextBox.Text + "','" + CNICtextBox.Text + "','" + dob + "','" +
                CLocnotextBox.Text + "','" + ClanetextBox.Text + "','" + CstreettextBox.Text + "','" + CcitytextBox.Text + "');";

            Commonclass.Save(sql);
            LoadGrid();
            Clear();
        }

        public void Update()
        {
            if (CIDtextBox.Text == "")
            {
                MessageBox.Show("Select a customer from the table first!");
                return;
            }

            string dob = CDOBdateTimePicker.Value.ToString("yyyy-MM-dd");

            string sql =
                "UPDATE Customer SET " +
                "C_Name='" + CnametextBox.Text + "', " +
                "NIC_No='" + CNICtextBox.Text + "', " +
                "DOB='" + dob + "', " +
                "Location_No='" + CLocnotextBox.Text + "', " +
                "Lane='" + ClanetextBox.Text + "', " +
                "Street='" + CstreettextBox.Text + "', " +
                "city='" + CcitytextBox.Text + "' " +
                "WHERE C_ID=" + CIDtextBox.Text + ";";

            Commonclass.update(sql);
            LoadGrid();
            Clear();
        }

        public void Delete()
        {
            if (CIDtextBox.Text == "")
            {
                MessageBox.Show("Select a customer from the table first!");
                return;
            }

            // Must delete contacts first because FK exists
            string sql =
                "DELETE FROM Customer_Contact WHERE C_FK=" + CIDtextBox.Text + ";" +
                "DELETE FROM Customer WHERE C_ID=" + CIDtextBox.Text + ";";

            Commonclass.Delete(sql);
            LoadGrid();
            Clear();
        }

        public void Clear()
        {
            CIDtextBox.Text = "";
            CnametextBox.Text = "";
            CNICtextBox.Text = "";
            CLocnotextBox.Text = "";
            ClanetextBox.Text = "";
            CstreettextBox.Text = "";
            CcitytextBox.Text = "";
            CDOBdateTimePicker.Value = DateTime.Now;
        }

        public void FillToBoxes(DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = CustomerdataGridView.Rows[e.RowIndex];

            CIDtextBox.Text = row.Cells["C_ID"].Value.ToString();
            CnametextBox.Text = row.Cells["C_Name"].Value.ToString();
            CNICtextBox.Text = row.Cells["NIC_No"].Value.ToString();

            if (row.Cells["DOB"].Value != null && row.Cells["DOB"].Value.ToString() != "")
                CDOBdateTimePicker.Value = Convert.ToDateTime(row.Cells["DOB"].Value);

            CLocnotextBox.Text = row.Cells["Location_No"].Value.ToString();
            ClanetextBox.Text = row.Cells["Lane"].Value.ToString();
            CstreettextBox.Text = row.Cells["Street"].Value.ToString();
            CcitytextBox.Text = row.Cells["city"].Value.ToString();
        }
    }
}
