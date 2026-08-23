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

namespace Foodhub
{
    public partial class Dashboard : Form
    {
        CommonCodeDesign codeDesign = new CommonCodeDesign();

        public Dashboard()
        {
            InitializeComponent();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }

        private void Customerbtn_Click(object sender, EventArgs e)
        {
            Customer customer = new Customer();
            codeDesign.EmbedFormIntoPanel(customer, Container);
        }

        private void Customer_ContactBtn_Click(object sender, EventArgs e)
        {
            Customer_Contact customer_Contact = new Customer_Contact();
            codeDesign.EmbedFormIntoPanel(customer_Contact, Container);
        }

        private void Orderbtn_Click(object sender, EventArgs e)
        {
            Order orders = new Order();
            codeDesign.EmbedFormIntoPanel(orders, Container);
        }

        private void Itembtn_Click(object sender, EventArgs e)
        {
            Item item = new Item();
            codeDesign.EmbedFormIntoPanel(item, Container);
        }

        private void Ingredientbtn_Click(object sender, EventArgs e)
        {
            Ingredient ingredient = new Ingredient();
            codeDesign.EmbedFormIntoPanel(ingredient, Container);
        }

        private void Or_Itdetailsbtn_Click(object sender, EventArgs e)
        {
            Or_Itdetail or_Itdetail = new Or_Itdetail();
            codeDesign.EmbedFormIntoPanel(or_Itdetail, Container);
        }

        private void It_Indetailsbtn_Click(object sender, EventArgs e)
        {
            It_Indetail it_Indetail = new It_Indetail();
            codeDesign.EmbedFormIntoPanel(it_Indetail, Container);
        }

        private void Riderbtn_Click(object sender, EventArgs e)
        {
            S_Rider rider = new S_Rider();
            codeDesign.EmbedFormIntoPanel(rider, Container);
        }

        private void Bikebtn_Click(object sender, EventArgs e)
        {
            S_Bike bike = new S_Bike();
            codeDesign.EmbedFormIntoPanel(bike, Container);
        }

        private void Bi_Ri_debtn_Click(object sender, EventArgs e)
        {
            Bi_Ri_de bi_Ri_de = new Bi_Ri_de();
            codeDesign.EmbedFormIntoPanel(bi_Ri_de, Container);
        }

        private void Rid_Attendancebtn_Click(object sender, EventArgs e)
        {
            Rid_Attendance rid_Attendance = new Rid_Attendance();
            codeDesign.EmbedFormIntoPanel(rid_Attendance, Container);
        }

        private void St_Attendancebtn_Click(object sender, EventArgs e)
        {
            St_Attendance st_Attendance = new St_Attendance();
            codeDesign.EmbedFormIntoPanel(st_Attendance, Container);
        }

        private void Staffbtn_Click(object sender, EventArgs e)
        {
            Staff staff = new Staff();
            codeDesign.EmbedFormIntoPanel(staff, Container);
        }

        private void Adminbtn_Click(object sender, EventArgs e)
        {
            Admin admin = new Admin();
            codeDesign.EmbedFormIntoPanel(admin, Container);
        }

        private void Dependentbtn_Click(object sender, EventArgs e)
        {
            Dependent dependent = new Dependent();
            codeDesign.EmbedFormIntoPanel(dependent, Container);
        }

        private void Themebtn_Click(object sender, EventArgs e)
        {
            Theme theme = new Theme();
            codeDesign.EmbedFormIntoPanel(theme, Container);
        }

        private void Logoutbtn_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to log out?", "Confirm Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Loginpage login = new Loginpage();   
                login.Show();
                this.Close();
            }
        }

    }
}
