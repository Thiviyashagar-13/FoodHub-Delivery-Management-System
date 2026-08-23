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
    public partial class Customer_Contact : Form
    {
        Customer_Contactclass contact;

        public Customer_Contact()
        {
            InitializeComponent();
        }

        private void Customer_Contact_Load(object sender, EventArgs e)
        {
            contact = new Customer_Contactclass(
                ContactIDtextBox,
                CIDcomboBox,
                ContactNotextBox,
                Customer_ContactdataGridView
            );

            contact.LoadCustomerIDs();
            contact.LoadGrid();
        }

        private void Savebtn_Click(object sender, EventArgs e)
        {
            contact.Save();
        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            contact.Update();
        }

        private void Deletebtn_Click(object sender, EventArgs e)
        {
            contact.Delete();
        }

        private void Clearbtn_Click(object sender, EventArgs e)
        {
            contact.Clear();
        }

        private void Customer_ContactdataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            contact.FillToBoxes(e);
        }
    }
}
