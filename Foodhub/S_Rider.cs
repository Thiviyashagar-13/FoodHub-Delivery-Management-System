using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Foodhub
{
    public partial class S_Rider : Form
    {
        S_Riderclass rider;

        public S_Rider()
        {
            InitializeComponent();
        }

        private void S_Rider_Load(object sender, EventArgs e)
        {
            rider = new S_Riderclass(
                RIDtextBox, FnametextBox, MnametextBox, LnametextBox,
                mobilenotextBox, nictextBox, RaddtextBox,
                DOBdateTimePicker, agetextBox, licencenotextBox,
                AdminIDcomboBox, S_RiderdataGridView
            );

            rider.LoadAdminCombo();
            rider.LoadGrid();
        }

        private void Savebtn_Click(object sender, EventArgs e)
        {
            rider.Save();
        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            rider.Update();
        }

        private void Deletebtn_Click(object sender, EventArgs e)
        {
            rider.Delete();
        }

        private void Clearbtn_Click(object sender, EventArgs e)
        {
            rider.Clear();
        }

        private void S_RiderdataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            rider.FillToBoxes(e);
        }
    }
}
