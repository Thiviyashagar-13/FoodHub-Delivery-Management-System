using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Foodhub
{
    internal class Themeclass
    {
        private TextBox themeIDtextBox, colourtextBox;
        private DataGridView ThemedataGridView;

        public Themeclass(TextBox themeId, TextBox colour, DataGridView dgv)
        {
            themeIDtextBox = themeId;
            colourtextBox = colour;
            ThemedataGridView = dgv;
        }

        public void LoadGrid()
        {
            string sql = "SELECT Theme_ID, colour FROM Theme";
            Commonclass.loadGridView(sql, ThemedataGridView);
        }

        private bool IsEmpty()
        {
            if (colourtextBox.Text == "")
            {
                MessageBox.Show("Please enter colour!");
                return true;
            }
            return false;
        }

        public void Save()
        {
            if (IsEmpty()) return;

            string sql = "INSERT INTO Theme(colour) VALUES('" + colourtextBox.Text + "')";
            Commonclass.Save(sql);
            LoadGrid();
            Clear();
        }

        public void Update()
        {
            if (themeIDtextBox.Text == "")
            {
                MessageBox.Show("Select a theme from the table first!");
                return;
            }

            if (IsEmpty()) return;

            string sql =
                "UPDATE Theme SET colour='" + colourtextBox.Text + "' " +
                "WHERE Theme_ID=" + themeIDtextBox.Text;

            Commonclass.update(sql);
            LoadGrid();
            Clear();
        }

        public void Delete()
        {
            if (themeIDtextBox.Text == "")
            {
                MessageBox.Show("Select a theme from the table first!");
                return;
            }

            string sql =
                "DELETE FROM Bike WHERE Theme_FK=" + themeIDtextBox.Text + ";" +
                "DELETE FROM Theme WHERE Theme_ID=" + themeIDtextBox.Text + ";";

            Commonclass.Delete(sql);
            LoadGrid();
            Clear();
        }

        public void Clear()
        {
            themeIDtextBox.Text = "";
            colourtextBox.Text = "";
        }

        public void FillToBoxes(DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = ThemedataGridView.Rows[e.RowIndex];

            themeIDtextBox.Text = row.Cells["Theme_ID"].Value.ToString();
            colourtextBox.Text = row.Cells["colour"].Value.ToString();
        }
    }
}
