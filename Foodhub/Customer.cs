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
    public partial class Customer : Form
    {
        Customerclass customer;
        public Customer()
        {
            InitializeComponent();
        }

        private void Customer_Load(object sender, EventArgs e)
        {
            customer = new Customerclass(
               CIDtextBox, CnametextBox, CNICtextBox,
               CDOBdateTimePicker, CLocnotextBox, ClanetextBox, CstreettextBox, CcitytextBox,
               CustomerdataGridView
           );

            customer.LoadGrid();
        }

        private void Savebtn_Click(object sender, EventArgs e)
        {
            customer.Save();
        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            customer.Update();
        }

        private void Deletebtn_Click(object sender, EventArgs e)
        {
            customer.Delete();
        }

        private void Clearbtn_Click(object sender, EventArgs e)
        {
            customer.Clear();
        }

        private void CustomerdataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            customer.FillToBoxes(e);
        }
    }
}
