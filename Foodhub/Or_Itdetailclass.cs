using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Foodhub
{
    internal class Or_Itdetailclass
    {
        private TextBox OrItIDtextBox;
        private ComboBox OIDcomboBox, IIDcomboBox;
        private DataGridView Or_ItdetaildataGridView;

        public Or_Itdetailclass(TextBox orItId, ComboBox oId, ComboBox iId, DataGridView dgv)
        {
            OrItIDtextBox = orItId;
            OIDcomboBox = oId;
            IIDcomboBox = iId;
            Or_ItdetaildataGridView = dgv;
        }

        public void LoadCombos()
        {
            Commonclass.LoadComboBox("SELECT O_ID, O_ID FROM Orders", OIDcomboBox, "O_ID", "O_ID");

            Commonclass.LoadComboBox("SELECT I_ID, I_Name FROM Item", IIDcomboBox, "I_ID", "I_Name");
        }

        public void LoadGrid()
        {
            string sql =
                "SELECT od.Or_It_ID, od.O_FK, od.I_FK, i.I_Name " +
                "FROM Or_Itdetail od " +
                "INNER JOIN Item i ON od.I_FK = i.I_ID";

            Commonclass.loadGridView(sql, Or_ItdetaildataGridView);
        }

        public void Save()
        {
            if (OIDcomboBox.SelectedValue == null || IIDcomboBox.SelectedValue == null)
            {
                MessageBox.Show("Please select Order and Item!");
                return;
            }

            string sql =
                "INSERT INTO Or_Itdetail(I_FK,O_FK) VALUES(" +
                IIDcomboBox.SelectedValue + "," + OIDcomboBox.SelectedValue + ")";

            Commonclass.Save(sql);
            LoadGrid();
            Clear();
        }

        public void Update()
        {
            if (OrItIDtextBox.Text == "")
            {
                MessageBox.Show("Select a record from the table first!");
                return;
            }

            string sql =
                "UPDATE Or_Itdetail SET " +
                "I_FK=" + IIDcomboBox.SelectedValue + ", " +
                "O_FK=" + OIDcomboBox.SelectedValue + " " +
                "WHERE Or_It_ID=" + OrItIDtextBox.Text;

            Commonclass.update(sql);
            LoadGrid();
            Clear();
        }

        public void Delete()
        {
            if (OrItIDtextBox.Text == "")
            {
                MessageBox.Show("Select a record from the table first!");
                return;
            }

            string sql = "DELETE FROM Or_Itdetail WHERE Or_It_ID=" + OrItIDtextBox.Text;

            Commonclass.Delete(sql);
            LoadGrid();
            Clear();
        }

        public void Clear()
        {
            OrItIDtextBox.Text = "";

            if (OIDcomboBox.Items.Count > 0) OIDcomboBox.SelectedIndex = 0;
            if (IIDcomboBox.Items.Count > 0) IIDcomboBox.SelectedIndex = 0;
        }

        public void FillToBoxes(DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = Or_ItdetaildataGridView.Rows[e.RowIndex];

            OrItIDtextBox.Text = row.Cells["Or_It_ID"].Value.ToString();

            OIDcomboBox.SelectedValue = row.Cells["O_FK"].Value;
            IIDcomboBox.SelectedValue = row.Cells["I_FK"].Value;
        }
    }
}
