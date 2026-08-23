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
    public partial class Dependent : Form
    {
        Dependentclass dep;

        public Dependent()
        {
            InitializeComponent();
        }

        private void Dependent_Load(object sender, EventArgs e)
        {
            dep = new Dependentclass(
                R_IDFKcomboBox,
                NametextBox,
                RelationshiptextBox,
                DOBdateTimePicker,
                Mobile_NotextBox,
                DependentdataGridView
            );

            dep.LoadRiderCombo();
            dep.LoadGrid();
        }

        private void Savebtn_Click(object sender, EventArgs e)
        {
            dep.Save();
        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            dep.Update();
        }

        private void Deletebtn_Click(object sender, EventArgs e)
        {
            dep.Delete();
        }

        private void Clearbtn_Click(object sender, EventArgs e)
        {
            dep.Clear();
        }

        private void DependentdataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dep.FillToBoxes(e);
        }
    }
}
