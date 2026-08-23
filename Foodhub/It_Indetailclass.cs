using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Foodhub
{
    internal class It_Indetailclass
    {
        private TextBox ItInIDtextBox;
        private ComboBox IIDcomboBox, INIDcomboBox;
        private DataGridView It_IndetaildataGridView;

        public It_Indetailclass(TextBox itInId, ComboBox iId, ComboBox inId, DataGridView dgv)
        {
            ItInIDtextBox = itInId;
            IIDcomboBox = iId;
            INIDcomboBox = inId;
            It_IndetaildataGridView = dgv;
        }

        public void LoadCombos()
        {
            Commonclass.LoadComboBox("SELECT I_ID, I_Name FROM Item", IIDcomboBox, "I_ID", "I_Name");

            Commonclass.LoadComboBox("SELECT IN_ID, IN_Name FROM Ingredient", INIDcomboBox, "IN_ID", "IN_Name");
        }

        public void LoadGrid()
        {
            string sql =
                "SELECT x.It_In_ID, x.I_FK, i.I_Name, x.IN_FK, ing.IN_Name " +
                "FROM It_Indetail x " +
                "INNER JOIN Item i ON x.I_FK = i.I_ID " +
                "INNER JOIN Ingredient ing ON x.IN_FK = ing.IN_ID";

            Commonclass.loadGridView(sql, It_IndetaildataGridView);
        }

        public void Save()
        {
            if (IIDcomboBox.SelectedValue == null || INIDcomboBox.SelectedValue == null)
            {
                MessageBox.Show("Please select Item and Ingredient!");
                return;
            }

            string sql =
                "INSERT INTO It_Indetail(I_FK,IN_FK) VALUES(" +
                IIDcomboBox.SelectedValue + "," + INIDcomboBox.SelectedValue + ")";

            Commonclass.Save(sql);
            LoadGrid();
            Clear();
        }

        public void Update()
        {
            if (ItInIDtextBox.Text == "")
            {
                MessageBox.Show("Select a record from the table first!");
                return;
            }

            string sql =
                "UPDATE It_Indetail SET " +
                "I_FK=" + IIDcomboBox.SelectedValue + ", " +
                "IN_FK=" + INIDcomboBox.SelectedValue + " " +
                "WHERE It_In_ID=" + ItInIDtextBox.Text;

            Commonclass.update(sql);
            LoadGrid();
            Clear();
        }

        public void Delete()
        {
            if (ItInIDtextBox.Text == "")
            {
                MessageBox.Show("Select a record from the table first!");
                return;
            }

            string sql = "DELETE FROM It_Indetail WHERE It_In_ID=" + ItInIDtextBox.Text;

            Commonclass.Delete(sql);
            LoadGrid();
            Clear();
        }

        public void Clear()
        {
            ItInIDtextBox.Text = "";

            if (IIDcomboBox.Items.Count > 0) IIDcomboBox.SelectedIndex = 0;
            if (INIDcomboBox.Items.Count > 0) INIDcomboBox.SelectedIndex = 0;
        }

        public void FillToBoxes(DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = It_IndetaildataGridView.Rows[e.RowIndex];

            ItInIDtextBox.Text = row.Cells["It_In_ID"].Value.ToString();

            IIDcomboBox.SelectedValue = row.Cells["I_FK"].Value;
            INIDcomboBox.SelectedValue = row.Cells["IN_FK"].Value;
        }
    }
}
