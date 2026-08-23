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
    public partial class Bi_Ri_de : Form
    {
        Bi_Ri_declass br;

        public Bi_Ri_de()
        {
            InitializeComponent();
        }

        private void Bi_Ri_de_Load(object sender, EventArgs e)
        {
            br = new Bi_Ri_declass(
                R_IDFKcomboBox, Reg_NoFKcomboBox,
                Bi_Ri_IDtextBox, Bi_Ri_IDDatedateTimePicker,
                StartmetertextBox, EndmetertextBox,
                Bi_Ri_dedataGridView
            );

            br.LoadCombos();
            br.LoadGrid();
        }

        private void Savebtn_Click(object sender, EventArgs e)
        {
            br.Save();
        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            br.Update();
        }

        private void Deletebtn_Click(object sender, EventArgs e)
        {
            br.Delete();
        }

        private void Clearbtn_Click(object sender, EventArgs e)
        {
            br.Clear();
        }
    }
}
