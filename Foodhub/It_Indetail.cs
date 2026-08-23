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
    public partial class It_Indetail : Form
    {
        It_Indetailclass itIn;

        public It_Indetail()
        {
            InitializeComponent();
        }

        private void It_Indetail_Load(object sender, EventArgs e)
        {
            itIn = new It_Indetailclass(
                ItInIDtextBox,     
                IIDcomboBox,       
                INIDcomboBox,      
                It_IndetaildataGridView
            );

            itIn.LoadCombos();
            itIn.LoadGrid();
        }

        private void Savebtn_Click(object sender, EventArgs e)
        {
            itIn.Save();
        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            itIn.Update();
        }

        private void Deletebtn_Click(object sender, EventArgs e)
        {
            itIn.Delete();
        }

        private void Clearbtn_Click(object sender, EventArgs e)
        {
            itIn.Clear();
        }

        private void It_IndetaildataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            itIn.FillToBoxes(e);
        }
    }
}
