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
    public partial class Or_Itdetail : Form
    {
        Or_Itdetailclass orItem;

        public Or_Itdetail()
        {
            InitializeComponent();
        }

        private void Or_Itdetail_Load(object sender, EventArgs e)
        {
            orItem = new Or_Itdetailclass(
                OrItIDtextBox,     
                OIDcomboBox,       
                IIDcomboBox,       
                Or_ItdetaildataGridView
            );

            orItem.LoadCombos();
            orItem.LoadGrid();
        }

        private void Savebtn_Click(object sender, EventArgs e)
        {
            orItem.Save();
        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            orItem.Update();
        }

        private void Deletebtn_Click(object sender, EventArgs e)
        {
            orItem.Delete();
        }

        private void Clearbtn_Click(object sender, EventArgs e)
        {
            orItem.Clear();
        }

        private void Or_ItdetaildataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            orItem.FillToBoxes(e);
        }
    }
}
