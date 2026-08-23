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
    public partial class Admin : Form
    {
        Adminclass admin;

        public Admin()
        {
            InitializeComponent();
        }

        private void Admin_Load(object sender, EventArgs e)
        {
            admin = new Adminclass(
                adminidtextBox,
                adnametextBox,
                adcontactnotextBox,
                ademailtextBox,
                adusernametextBox,
                adpasswordtextBox,
                AdmindataGridView
            );

            admin.LoadGrid();
        }

        private void Savebtn_Click(object sender, EventArgs e)
        {
            admin.Save();
        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            admin.Update();
        }

        private void Deletebtn_Click(object sender, EventArgs e)
        {
            admin.Delete();
        }

        private void Clearbtn_Click(object sender, EventArgs e)
        {
            admin.Clear();
        }

        private void AdmindataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            admin.FillToBoxes(e);
        }
    }
}
