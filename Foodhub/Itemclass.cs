using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Foodhub
{
    internal class Itemclass
    {
        private TextBox IIDtextBox, INametextBox, PricetextBox;
        private ComboBox CategorycomboBox;
        private DataGridView ItemdataGridView;

        public Itemclass(TextBox id, TextBox name, TextBox price, ComboBox category, DataGridView dgv)
        {
            IIDtextBox = id;
            INametextBox = name;
            PricetextBox = price;
            CategorycomboBox = category;
            ItemdataGridView = dgv;
        }

        public void LoadCategory()
        {
            CategorycomboBox.Items.Clear();
            CategorycomboBox.Items.Add("Burger");
            CategorycomboBox.Items.Add("Pizza");
            CategorycomboBox.Items.Add("Snack");
           

            if (CategorycomboBox.Items.Count > 0)
                CategorycomboBox.SelectedIndex = 0;
        }

        public void LoadGrid()
        {
            string sql = "SELECT I_ID, I_Name, Price, Category FROM Item";
            Commonclass.loadGridView(sql, ItemdataGridView);
        }

        private bool IsEmpty()
        {
            if (INametextBox.Text == "" || PricetextBox.Text == "" || CategorycomboBox.Text == "")
            {
                MessageBox.Show("Please fill all fields!");
                return true;
            }
            return false;
        }

        private bool PriceCheck()
        {
            int price;
            if (!int.TryParse(PricetextBox.Text, out price))
            {
                MessageBox.Show("Price must be a number!");
                return false;
            }
            return true;
        }

        public void Save()
        {
            if (IsEmpty()) return;
            if (!PriceCheck()) return;

            string sql =
                "INSERT INTO Item(I_Name,Price,Category) VALUES(" +
                "'" + INametextBox.Text + "'," +
                "" + PricetextBox.Text + "," +
                "'" + CategorycomboBox.Text + "')";

            Commonclass.Save(sql);
            LoadGrid();
            Clear();
        }

        public void Update()
        {
            if (IIDtextBox.Text == "")
            {
                MessageBox.Show("Select an item from the table first!");
                return;
            }

            if (IsEmpty()) return;
            if (!PriceCheck()) return;

            string sql =
                "UPDATE Item SET " +
                "I_Name='" + INametextBox.Text + "', " +
                "Price=" + PricetextBox.Text + ", " +
                "Category='" + CategorycomboBox.Text + "' " +
                "WHERE I_ID=" + IIDtextBox.Text;

            Commonclass.update(sql);
            LoadGrid();
            Clear();
        }

        public void Delete()
        {
            if (IIDtextBox.Text == "")
            {
                MessageBox.Show("Select an item from the table first!");
                return;
            }

            string sql = "DELETE FROM Item WHERE I_ID=" + IIDtextBox.Text;
            Commonclass.Delete(sql);

            LoadGrid();
            Clear();
        }

        public void Clear()
        {
            IIDtextBox.Text = "";
            INametextBox.Text = "";
            PricetextBox.Text = "";

            if (CategorycomboBox.Items.Count > 0)
                CategorycomboBox.SelectedIndex = 0;
        }

        public void FillToBoxes(DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = ItemdataGridView.Rows[e.RowIndex];

            IIDtextBox.Text = row.Cells["I_ID"].Value.ToString();
            INametextBox.Text = row.Cells["I_Name"].Value.ToString();
            PricetextBox.Text = row.Cells["Price"].Value.ToString();
            CategorycomboBox.Text = row.Cells["Category"].Value.ToString();
        }
    }
}
