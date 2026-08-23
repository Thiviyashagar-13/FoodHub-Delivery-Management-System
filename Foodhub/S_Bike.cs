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
    public partial class S_Bike : Form
    {
        S_Bikeclass bike;

        public S_Bike()
        {
            InitializeComponent();
        }

        private void S_Bike_Load(object sender, EventArgs e)
        {
            bike = new S_Bikeclass(
                Reg_notextBox, brandtextBox, PlatnotextBox, engnotextBox,
                colourtextBox, modeltextBox, BikeregdDateTimePicker,
                themeFkcomboBox, bikedataGridView
            );

            bike.LoadThemeCombo();
            bike.LoadGrid();
        }

        private void Savebtn_Click(object sender, EventArgs e)
        {
            bike.Save();
        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            bike.Update();
        }

        private void Deletebtn_Click(object sender, EventArgs e)
        {
            bike.Delete();
        }

        private void Clearbtn_Click(object sender, EventArgs e)
        {
            bike.Clear();
        }

        private void bikedataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            bike.FillToBoxes(e);
        }
    }
}
