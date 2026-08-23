using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Foodhub
{
    internal class Commonclass
    {
        private static SqlConnection Foodhub = new SqlConnection(@"Data Source=THIVIYASHAGAR\SQLEXPRESS;Initial Catalog=FoodHub1;Integrated Security=True;");
    
        public static DataTable DataLoad(string sql)
        { 
            SqlDataAdapter da = new SqlDataAdapter(sql, Foodhub);
            DataTable Dt = new DataTable();
            da.Fill(Dt);
            return Dt;
        }
        public static void LoadComboBox(string sql, ComboBox mybox, string idColumname, string nameCloumeName)
        {
            SqlDataAdapter da = new SqlDataAdapter(sql, Foodhub);
            DataTable dt = new DataTable();
            da.Fill(dt);

            mybox.DataSource = dt;
            mybox.DisplayMember = nameCloumeName;
            mybox.ValueMember = idColumname;
        }

        public static void loadGridView(string sql, DataGridView loadTable)
        {
            SqlDataAdapter da = new SqlDataAdapter(sql, Foodhub);
            DataTable dt = new DataTable();
            da.Fill(dt);
            loadTable.DataSource = dt;
        }

        private static int RunQuery(string sql)
        {
            Foodhub.Open();
            SqlCommand cmd = new SqlCommand(sql, Foodhub);
            int rows = cmd.ExecuteNonQuery();
            Foodhub.Close();
            return rows;
        }

        public static void Save(string sql)
        {
            try
            {
                int rows = RunQuery(sql);
                MessageBox.Show(rows > 0 ? "Save successfully" : "Sorry, try again");
            }
            catch (Exception ex)
            {
                Foodhub.Close();
                MessageBox.Show("An error Occurate " + ex.Message);
            }
        }

        public static void update(string sql)
        {
            try
            {
                if (MessageBox.Show("Do You Want to update ?", "Update Confirmation",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int rows = RunQuery(sql);
                    MessageBox.Show(rows > 0 ? "Updated Successfully" : "Contact the IT Department !");
                }
            }
            catch (Exception ex)
            {
                Foodhub.Close();
                MessageBox.Show("An error Occurate " + ex.Message);
            }
        }

        public static void Delete(string sql)
        {
            try
            {
                if (MessageBox.Show("Do You Want to delete ?", "Delete Confirmation",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int rows = RunQuery(sql);
                    MessageBox.Show(rows > 0 ? "Delete Successfully" : "Contact the IT Department !");
                }
            }
            catch (Exception ex)
            {
                Foodhub.Close();
                MessageBox.Show("An error Occurate " + ex.Message);
            }
        }

        public static void Clear(string sql)
        {
            try
            {
                if (MessageBox.Show("Do You Want to clear ?", "Clear Confirmation",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int rows = RunQuery(sql);
                    MessageBox.Show(rows > 0 ? "Clear Successfully" : "Contact the IT Department !");
                }
            }
            catch (Exception ex)
            {
                Foodhub.Close();
                MessageBox.Show("An error Occurate " + ex.Message);
            }
        }
    }
}
