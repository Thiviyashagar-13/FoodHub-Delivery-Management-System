using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Foodhub
{
    public partial class Registerpage : Form
    {
        
        public Registerpage()
        {
            InitializeComponent();
            
        }

        private void Registerpage_Load(object sender, EventArgs e)
        {

        }

        private void Registerbtn_Click(object sender, EventArgs e)
        {
            string name = RegnametextBox.Text.Trim();
            string username = RegusernametextBox.Text.Trim();
            string password = RegpasstextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please fill all fields!", "Warning");
                return;
            }

            string checkSql = "SELECT Username FROM Staff WHERE Username = '" + username + "'";
            DataTable dt = Commonclass.DataLoad(checkSql);

            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("This username already exists. Try another.", "Warning");
                return;
            }

            int defaultAdminId = 1;

            string sql =
                "INSERT INTO Staff (S_Name, Username, Password, Admin_FK) VALUES (" +
                "'" + name + "'," +
                "'" + username + "'," +
                "'" + password + "'," +
                defaultAdminId + ");";

            Commonclass.Save(sql);

            MessageBox.Show("Registration Successful!", "Success");

            Loginpage login = new Loginpage();
            login.Show();
            this.Close();
        }

        private void LogRegbtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            Loginpage login = new Loginpage();
            login.Show();
        }

    }
}
