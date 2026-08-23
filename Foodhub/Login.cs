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
using static System.Collections.Specialized.BitVector32;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Foodhub
{
    public partial class Loginpage : Form
    {
        public Loginpage()
        {
            InitializeComponent();
        }

        private void Loginbtn_Click(object sender, EventArgs e)
        {
            string username = Usernametext.Text.Trim();
            string password = Passwordtext.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter Username and Password", "Warning");
                return;
            }

            if (!StaffradioButton.Checked && !AdminradioButton.Checked)
            {
                MessageBox.Show("Please select Staff or Admin", "Warning");
                return;
            }

            try
            {
                if (AdminradioButton.Checked)
                {
                    string sql = "SELECT Username, Password FROM Admin " +
                                 "WHERE Username = '" + username + "' AND Password = '" + password + "';";

                    DataTable dt = Commonclass.DataLoad(sql);

                    if (dt.Rows.Count > 0)
                    {
                        Session.LoginRole = "Admin";
                        Session.LoginUsername = username;

                        MessageBox.Show("Login Success! Welcome Admin", "Success");

                        this.Hide();
                        Dashboard dash = new Dashboard();
                        dash.Show();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Admin Username or Password", "Error");
                    }
                }
                else if (StaffradioButton.Checked)
                {
                    string sql = "SELECT Username, Password FROM Staff " +
                                 "WHERE Username = '" + username + "' AND Password = '" + password + "';";

                    DataTable dt = Commonclass.DataLoad(sql);

                    if (dt.Rows.Count > 0)
                    {
                        Session.LoginRole = "Staff";
                        Session.LoginUsername = username;

                        MessageBox.Show("Login Success! Welcome Staff", "Success");

                        this.Hide();
                        Dashboard dash = new Dashboard();
                        dash.Show();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Staff Username or Password", "Error");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login Error: " + ex.Message, "Error");
            }
        }

        private void Regbtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            Registerpage reg = new Registerpage();
            reg.Show();
        }

        private void Loginpage_Load(object sender, EventArgs e)
        {

        }

    }
}
