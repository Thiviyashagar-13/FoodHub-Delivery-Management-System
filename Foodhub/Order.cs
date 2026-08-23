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
    public partial class Order : Form
    {
        Orderclass order;
        public Order()
        {
            InitializeComponent();
        }

        private void Order_Load(object sender, EventArgs e)
        {
            order = new Orderclass(
                OIDtextBox,
                OCIDcomboBox, OSIDcomboBox, ORIDcomboBox,
                ODATEdateTimePicker, OrdertimePicker, DispatchtimePicker,
                OpaymentcomboBox, OstatuscomboBox,
                OrderdataGridView
            );

            order.LoadCombos();
            order.LoadGrid();
        }

        private void Savebtn_Click(object sender, EventArgs e)
        {
            order.Save();
        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            order.Update();
        }

        private void Deletebtn_Click(object sender, EventArgs e)
        {
            order.Delete();
        }

        private void Clearbtn_Click(object sender, EventArgs e)
        {
            order.Clear();
        }

        private void OrderdataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            order.FillToBoxes(e);
        }
    }
}
