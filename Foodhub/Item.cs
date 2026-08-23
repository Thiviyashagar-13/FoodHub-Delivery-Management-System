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
    public partial class Item : Form
    {
        Itemclass item;

        public Item()
        {
            InitializeComponent();
        }

        private void Item_Load(object sender, EventArgs e)
        {
            item = new Itemclass(IIDtextBox, INametextBox, PricetextBox, CategorycomboBox, ItemdataGridView);

            item.LoadCategory();
            item.LoadGrid();
        }

        private void Savebtn_Click(object sender, EventArgs e)
        {
            item.Save();
        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            item.Update();
        }

        private void Deletebtn_Click(object sender, EventArgs e)
        {
            item.Delete();
        }

        private void Clearbtn_Click(object sender, EventArgs e)
        {
            item.Clear();
        }

        private void ItemdataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            item.FillToBoxes(e);
        }
    }
}
