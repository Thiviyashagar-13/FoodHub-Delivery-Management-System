using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Foodhub
{
    internal class Bi_Ri_declass
    {
        private ComboBox R_IDFKcomboBox, Reg_NoFKcomboBox;
        private TextBox Bi_Ri_IDtextBox, StartmetertextBox, EndmetertextBox;
        private DateTimePicker Bi_Ri_IDDatedateTimePicker;
        private DataGridView Bi_Ri_dedataGridView;

        public Bi_Ri_declass(ComboBox riderId, ComboBox bikeReg,
                             TextBox biRiId, DateTimePicker date,
                             TextBox startMeter, TextBox endMeter,
                             DataGridView dgv)
        {
            R_IDFKcomboBox = riderId;
            Reg_NoFKcomboBox = bikeReg;

            Bi_Ri_IDtextBox = biRiId;
            Bi_Ri_IDDatedateTimePicker = date;

            StartmetertextBox = startMeter;
            EndmetertextBox = endMeter;

            Bi_Ri_dedataGridView = dgv;
        }

        public void LoadCombos()
        {
            Commonclass.LoadComboBox("SELECT Reg_No, F_Name FROM Rider", R_IDFKcomboBox, "Reg_No", "F_Name");

            Commonclass.LoadComboBox("SELECT Reg_No, Plat_No FROM Bike", Reg_NoFKcomboBox, "Reg_No", "Plat_No");
        }

        public void LoadGrid()
        {
            string sql =
                "SELECT br.Bi_Ri_de AS Bi_Ri_ID, br.Date, br.Startmeter, br.Endmeter, " +
                "br.R_FK, r.F_Name, br.BIKE_FK, b.Plat_No " +
                "FROM Bi_Ri_de br " +
                "INNER JOIN Rider r ON br.R_FK = r.Reg_No " +
                "INNER JOIN Bike b ON br.BIKE_FK = b.Reg_No";

            Commonclass.loadGridView(sql, Bi_Ri_dedataGridView);
        }

        private bool IsEmpty()
        {
            if (R_IDFKcomboBox.SelectedValue == null || Reg_NoFKcomboBox.SelectedValue == null ||
                StartmetertextBox.Text == "" || EndmetertextBox.Text == "")
            {
                MessageBox.Show("Please fill all fields!");
                return true;
            }
            return false;
        }

        private bool MeterCheck()
        {
            int s, e;
            if (!int.TryParse(StartmetertextBox.Text, out s) || !int.TryParse(EndmetertextBox.Text, out e))
            {
                MessageBox.Show("Startmeter and Endmeter must be numbers!");
                return false;
            }
            if (e < s)
            {
                MessageBox.Show("Endmeter must be greater than Startmeter!");
                return false;
            }
            return true;
        }

        public void Save()
        {
            if (IsEmpty()) return;
            if (!MeterCheck()) return;

            string date = Bi_Ri_IDDatedateTimePicker.Value.ToString("yyyy-MM-dd");

            string sql =
                "INSERT INTO Bi_Ri_de(Startmeter,Endmeter,Date,BIKE_FK,R_FK) VALUES(" +
                StartmetertextBox.Text + "," +
                EndmetertextBox.Text + "," +
                "'" + date + "'," +
                Reg_NoFKcomboBox.SelectedValue + "," +
                R_IDFKcomboBox.SelectedValue + ")";

            Commonclass.Save(sql);
            LoadGrid();
            Clear();
        }

        public void Update()
        {
            if (Bi_Ri_IDtextBox.Text == "")
            {
                MessageBox.Show("Select a record from the table first!");
                return;
            }

            if (IsEmpty()) return;
            if (!MeterCheck()) return;

            string date = Bi_Ri_IDDatedateTimePicker.Value.ToString("yyyy-MM-dd");

            string sql =
                "UPDATE Bi_Ri_de SET " +
                "Startmeter=" + StartmetertextBox.Text + ", " +
                "Endmeter=" + EndmetertextBox.Text + ", " +
                "Date='" + date + "', " +
                "BIKE_FK=" + Reg_NoFKcomboBox.SelectedValue + ", " +
                "R_FK=" + R_IDFKcomboBox.SelectedValue + " " +
                "WHERE Bi_Ri_de=" + Bi_Ri_IDtextBox.Text;

            Commonclass.update(sql);
            LoadGrid();
            Clear();
        }

        public void Delete()
        {
            if (Bi_Ri_IDtextBox.Text == "")
            {
                MessageBox.Show("Select a record from the table first!");
                return;
            }

            string sql = "DELETE FROM Bi_Ri_de WHERE Bi_Ri_de=" + Bi_Ri_IDtextBox.Text;

            Commonclass.Delete(sql);
            LoadGrid();
            Clear();
        }

        public void Clear()
        {
            Bi_Ri_IDtextBox.Text = "";
            StartmetertextBox.Text = "";
            EndmetertextBox.Text = "";
            Bi_Ri_IDDatedateTimePicker.Value = DateTime.Now;

            if (R_IDFKcomboBox.Items.Count > 0) R_IDFKcomboBox.SelectedIndex = 0;
            if (Reg_NoFKcomboBox.Items.Count > 0) Reg_NoFKcomboBox.SelectedIndex = 0;
        }

        public void FillToBoxes(DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = Bi_Ri_dedataGridView.Rows[e.RowIndex];

            Bi_Ri_IDtextBox.Text = row.Cells["Bi_Ri_ID"].Value.ToString();

            if (row.Cells["Date"].Value != null && row.Cells["Date"].Value.ToString() != "")
                Bi_Ri_IDDatedateTimePicker.Value = Convert.ToDateTime(row.Cells["Date"].Value);

            StartmetertextBox.Text = row.Cells["Startmeter"].Value.ToString();
            EndmetertextBox.Text = row.Cells["Endmeter"].Value.ToString();

            R_IDFKcomboBox.SelectedValue = row.Cells["R_FK"].Value;
            Reg_NoFKcomboBox.SelectedValue = row.Cells["BIKE_FK"].Value;
        }
    }
}
