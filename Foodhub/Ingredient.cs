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
    public partial class Ingredient : Form
    {
        Ingredientclass ingredient;

        public Ingredient()
        {
            InitializeComponent();
        }

        private void Ingredient_Load(object sender, EventArgs e)
        {
            ingredient = new Ingredientclass(INIDtextBox, INNametextBox, QuantitytextBox, IngredientdataGridView);
            ingredient.LoadGrid();
        }

        private void Savebtn_Click(object sender, EventArgs e)
        {
            ingredient.Save();
        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            ingredient.Update();
        }

        private void Deletebtn_Click(object sender, EventArgs e)
        {
            ingredient.Delete();
        }

        private void Clearbtn_Click(object sender, EventArgs e)
        {
            ingredient.Clear();
        }

        private void IngredientdataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            ingredient.FillToBoxes(e);
        }
    }
}
