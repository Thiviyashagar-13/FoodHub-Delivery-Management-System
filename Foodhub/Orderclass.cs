using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Foodhub
{
    internal class Orderclass
    {
        private TextBox OIDtextBox;
        private ComboBox OCIDcomboBox, OSIDcomboBox, ORIDcomboBox, OpaymentcomboBox, OstatuscomboBox;
        private DateTimePicker ODATEdateTimePicker, OrdertimePicker, DispatchtimePicker;
        private DataGridView OrderdataGridView;

        public Orderclass(TextBox oid, ComboBox cid, ComboBox sid, ComboBox rid,
                          DateTimePicker date, DateTimePicker orderTime, DateTimePicker dispatchTime,
                          ComboBox payment, ComboBox status, DataGridView dgv)
        {
            OIDtextBox = oid;
            OCIDcomboBox = cid;
            OSIDcomboBox = sid;
            ORIDcomboBox = rid;

            ODATEdateTimePicker = date;
            OrdertimePicker = orderTime;
            DispatchtimePicker = dispatchTime;

            OpaymentcomboBox = payment;
            OstatuscomboBox = status;

            OrderdataGridView = dgv;
        }

        public void LoadCombos()
        {
            Commonclass.LoadComboBox("SELECT C_ID, C_Name FROM Customer", OCIDcomboBox, "C_ID", "C_Name");

            Commonclass.LoadComboBox("SELECT S_ID, S_Name FROM Staff", OSIDcomboBox, "S_ID", "S_Name");

            Commonclass.LoadComboBox("SELECT Reg_No, F_Name FROM Rider", ORIDcomboBox, "Reg_No", "F_Name");

            OpaymentcomboBox.Items.Clear();
            OpaymentcomboBox.Items.Add("Cash");
            OpaymentcomboBox.Items.Add("Card");
            OpaymentcomboBox.Items.Add("Online");

            OstatuscomboBox.Items.Clear();
            OstatuscomboBox.Items.Add("Pending");
            OstatuscomboBox.Items.Add("Processing");
            OstatuscomboBox.Items.Add("Delivered");
            OstatuscomboBox.Items.Add("Cancelled");
        }

        public void LoadGrid()
        {
            string sql =
                "SELECT O.O_ID, O.Date, O.Ordertime, O.Dispatchtime, " +
                "O.C_FK, O.S_FK, O.R_FK " +
                "FROM Orders O";

            Commonclass.loadGridView(sql, OrderdataGridView);
        }

        public void Save()
        {
            if (OCIDcomboBox.SelectedValue == null || OSIDcomboBox.SelectedValue == null || ORIDcomboBox.SelectedValue == null)
            {
                MessageBox.Show("Please select Customer, Staff and Rider!");
                return;
            }

            string date = ODATEdateTimePicker.Value.ToString("yyyy-MM-dd");
            string orderTime = OrdertimePicker.Value.ToString("HH:mm:ss");
            string dispatchTime = DispatchtimePicker.Value.ToString("HH:mm:ss");

            string sql =
                "INSERT INTO Orders(Date,Ordertime,Dispatchtime,C_FK,S_FK,R_FK) VALUES(" +
                "'" + date + "','" + orderTime + "','" + dispatchTime + "'," +
                OCIDcomboBox.SelectedValue + "," + OSIDcomboBox.SelectedValue + "," + ORIDcomboBox.SelectedValue + ")";

            Commonclass.Save(sql);
            LoadGrid();
            Clear();
        }

        public void Update()
        {
            if (OIDtextBox.Text == "")
            {
                MessageBox.Show("Select an order from the table first!");
                return;
            }

            string date = ODATEdateTimePicker.Value.ToString("yyyy-MM-dd");
            string orderTime = OrdertimePicker.Value.ToString("HH:mm:ss");
            string dispatchTime = DispatchtimePicker.Value.ToString("HH:mm:ss");

            string sql =
                "UPDATE Orders SET " +
                "Date='" + date + "', " +
                "Ordertime='" + orderTime + "', " +
                "Dispatchtime='" + dispatchTime + "', " +
                "C_FK=" + OCIDcomboBox.SelectedValue + ", " +
                "S_FK=" + OSIDcomboBox.SelectedValue + ", " +
                "R_FK=" + ORIDcomboBox.SelectedValue + " " +
                "WHERE O_ID=" + OIDtextBox.Text;

            Commonclass.update(sql);
            LoadGrid();
            Clear();
        }

        public void Delete()
        {
            if (OIDtextBox.Text == "")
            {
                MessageBox.Show("Select an order from the table first!");
                return;
            }

            string sql = "DELETE FROM Orders WHERE O_ID=" + OIDtextBox.Text;
            Commonclass.Delete(sql);

            LoadGrid();
            Clear();
        }

        public void Clear()
        {
            OIDtextBox.Text = "";
            ODATEdateTimePicker.Value = DateTime.Now;
            OrdertimePicker.Value = DateTime.Now;
            DispatchtimePicker.Value = DateTime.Now;

            if (OCIDcomboBox.Items.Count > 0) OCIDcomboBox.SelectedIndex = 0;
            if (OSIDcomboBox.Items.Count > 0) OSIDcomboBox.SelectedIndex = 0;
            if (ORIDcomboBox.Items.Count > 0) ORIDcomboBox.SelectedIndex = 0;

            if (OpaymentcomboBox.Items.Count > 0) OpaymentcomboBox.SelectedIndex = 0;
            if (OstatuscomboBox.Items.Count > 0) OstatuscomboBox.SelectedIndex = 0;
        }

        public void FillToBoxes(DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = OrderdataGridView.Rows[e.RowIndex];

            OIDtextBox.Text = row.Cells["O_ID"].Value.ToString();

            if (row.Cells["Date"].Value != null)
                ODATEdateTimePicker.Value = Convert.ToDateTime(row.Cells["Date"].Value);

            if (row.Cells["Ordertime"].Value != null)
                OrdertimePicker.Value = DateTime.Today + TimeSpan.Parse(row.Cells["Ordertime"].Value.ToString());

            if (row.Cells["Dispatchtime"].Value != null)
                DispatchtimePicker.Value = DateTime.Today + TimeSpan.Parse(row.Cells["Dispatchtime"].Value.ToString());

            OCIDcomboBox.SelectedValue = row.Cells["C_FK"].Value;
            OSIDcomboBox.SelectedValue = row.Cells["S_FK"].Value;
            ORIDcomboBox.SelectedValue = row.Cells["R_FK"].Value;
        }
    }
}
