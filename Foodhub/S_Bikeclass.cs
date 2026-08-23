using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Foodhub
{
    internal class S_Bikeclass
    {
        private TextBox Reg_notextBox, brandtextBox, PlatnotextBox, engnotextBox, colourtextBox, modeltextBox;
        private DateTimePicker BikeregdDateTimePicker;
        private ComboBox themeFkcomboBox;
        private DataGridView bikedataGridView;

        public S_Bikeclass(TextBox regNo, TextBox brand, TextBox platNo, TextBox engNo,
                           TextBox colour, TextBox model, DateTimePicker regDate,
                           ComboBox themeId, DataGridView dgv)
        {
            Reg_notextBox = regNo;
            brandtextBox = brand;
            PlatnotextBox = platNo;
            engnotextBox = engNo;
            colourtextBox = colour;
            modeltextBox = model;

            BikeregdDateTimePicker = regDate;
            themeFkcomboBox = themeId;
            bikedataGridView = dgv;
        }

        public void LoadThemeCombo()
        {
            Commonclass.LoadComboBox("SELECT Theme_ID, colour FROM Theme", themeFkcomboBox, "Theme_ID", "colour");
        }

        public void LoadGrid()
        {
            string sql =
                "SELECT b.Reg_No, b.Eng_no, b.Plat_No, b.Brand, b.Model, b.Bike_reddate, b.Colour, b.Theme_FK, t.colour AS ThemeColour " +
                "FROM Bike b " +
                "INNER JOIN Theme t ON b.Theme_FK = t.Theme_ID";

            Commonclass.loadGridView(sql, bikedataGridView);
        }

        private bool IsEmpty()
        {
            if (brandtextBox.Text == "" || PlatnotextBox.Text == "" || engnotextBox.Text == "" ||
                colourtextBox.Text == "" || modeltextBox.Text == "" || themeFkcomboBox.SelectedValue == null)
            {
                MessageBox.Show("Please fill all fields!");
                return true;
            }
            return false;
        }

        public void Save()
        {
            if (IsEmpty()) return;

            string regDate = BikeregdDateTimePicker.Value.ToString("yyyy-MM-dd");

            string sql =
                "INSERT INTO Bike(Eng_no,Plat_No,Brand,Model,Bike_reddate,Colour,Theme_FK) VALUES(" +
                "'" + engnotextBox.Text + "'," +
                "'" + PlatnotextBox.Text + "'," +
                "'" + brandtextBox.Text + "'," +
                "'" + modeltextBox.Text + "'," +
                "'" + regDate + "'," +
                "'" + colourtextBox.Text + "'," +
                "" + themeFkcomboBox.SelectedValue + ")";

            Commonclass.Save(sql);
            LoadGrid();
            Clear();
        }

        public void Update()
        {
            if (Reg_notextBox.Text == "")
            {
                MessageBox.Show("Select a bike from the table first!");
                return;
            }

            if (IsEmpty()) return;

            string regDate = BikeregdDateTimePicker.Value.ToString("yyyy-MM-dd");

            string sql =
                "UPDATE Bike SET " +
                "Eng_no='" + engnotextBox.Text + "', " +
                "Plat_No='" + PlatnotextBox.Text + "', " +
                "Brand='" + brandtextBox.Text + "', " +
                "Model='" + modeltextBox.Text + "', " +
                "Bike_reddate='" + regDate + "', " +
                "Colour='" + colourtextBox.Text + "', " +
                "Theme_FK=" + themeFkcomboBox.SelectedValue + " " +
                "WHERE Reg_No=" + Reg_notextBox.Text;

            Commonclass.update(sql);
            LoadGrid();
            Clear();
        }

        public void Delete()
        {
            if (Reg_notextBox.Text == "")
            {
                MessageBox.Show("Select a bike from the table first!");
                return;
            }

            string sql =
                "DELETE FROM Bi_Ri_de WHERE BIKE_FK=" + Reg_notextBox.Text + ";" +
                "DELETE FROM Bike WHERE Reg_No=" + Reg_notextBox.Text + ";";

            Commonclass.Delete(sql);
            LoadGrid();
            Clear();
        }

        public void Clear()
        {
            Reg_notextBox.Text = "";
            brandtextBox.Text = "";
            PlatnotextBox.Text = "";
            engnotextBox.Text = "";
            colourtextBox.Text = "";
            modeltextBox.Text = "";

            BikeregdDateTimePicker.Value = DateTime.Now;

            if (themeFkcomboBox.Items.Count > 0)
                themeFkcomboBox.SelectedIndex = 0;
        }

        public void FillToBoxes(DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = bikedataGridView.Rows[e.RowIndex];

            Reg_notextBox.Text = row.Cells["Reg_No"].Value.ToString();
            engnotextBox.Text = row.Cells["Eng_no"].Value.ToString();
            PlatnotextBox.Text = row.Cells["Plat_No"].Value.ToString();
            brandtextBox.Text = row.Cells["Brand"].Value.ToString();
            modeltextBox.Text = row.Cells["Model"].Value.ToString();
            colourtextBox.Text = row.Cells["Colour"].Value.ToString();

            if (row.Cells["Bike_reddate"].Value != null && row.Cells["Bike_reddate"].Value.ToString() != "")
                BikeregdDateTimePicker.Value = Convert.ToDateTime(row.Cells["Bike_reddate"].Value);

            themeFkcomboBox.SelectedValue = row.Cells["Theme_FK"].Value;
        }
    }
}
