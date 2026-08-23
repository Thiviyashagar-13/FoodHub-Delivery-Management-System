using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Foodhub
{
    internal class Ingredientclass
    {
        private TextBox INIDtextBox, INNametextBox, QuantitytextBox;
        private DataGridView IngredientdataGridView;

        public Ingredientclass(TextBox id, TextBox name, TextBox qty, DataGridView dgv)
        {
            INIDtextBox = id;
            INNametextBox = name;
            QuantitytextBox = qty;
            IngredientdataGridView = dgv;
        }

        public void LoadGrid()
        {
            string sql = "SELECT IN_ID, IN_Name, Quantity FROM Ingredient";
            Commonclass.loadGridView(sql, IngredientdataGridView);
        }

        private bool IsEmpty()
        {
            if (INNametextBox.Text == "" || QuantitytextBox.Text == "")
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
                "INSERT INTO Ingredient(IN_Name,Quantity) VALUES(" +
                "'" + INNametextBox.Text + "'," +
                "'" + QuantitytextBox.Text + "')";

            Commonclass.Save(sql);
            LoadGrid();
            Clear();
        }

        public void Update()
        {
            if (INIDtextBox.Text == "")
            {
                MessageBox.Show("Select an ingredient from the table first!");
                return;
            }

            if (IsEmpty()) return;

            string sql =
                "UPDATE Ingredient SET " +
                "IN_Name='" + INNametextBox.Text + "', " +
                "Quantity='" + QuantitytextBox.Text + "' " +
                "WHERE IN_ID=" + INIDtextBox.Text;

            Commonclass.update(sql);
            LoadGrid();
            Clear();
        }

        public void Delete()
        {
            if (INIDtextBox.Text == "")
            {
                MessageBox.Show("Select an ingredient from the table first!");
                return;
            }

            string sql = "DELETE FROM Ingredient WHERE IN_ID=" + INIDtextBox.Text;
            Commonclass.Delete(sql);

            LoadGrid();
            Clear();
        }

        public void Clear()
        {
            INIDtextBox.Text = "";
            INNametextBox.Text = "";
            QuantitytextBox.Text = "";
        }

        public void FillToBoxes(DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = IngredientdataGridView.Rows[e.RowIndex];

            INIDtextBox.Text = row.Cells["IN_ID"].Value.ToString();
            INNametextBox.Text = row.Cells["IN_Name"].Value.ToString();
            QuantitytextBox.Text = row.Cells["Quantity"].Value.ToString();
        }
    }
}
