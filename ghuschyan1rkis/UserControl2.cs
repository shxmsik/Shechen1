using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Shechen1.DB;



namespace Shechen1
{
    public partial class UserControl2: UserControl
    {
        public UserControl2()
        {
            InitializeComponent();
        }

        public void Fill (Table_Motorbike Motorbike)
        {
            labellDData.Text = Motorbike.ID.ToString();
            labelModelData.Text = Motorbike.Model.ToString();
            labelBrandData.Text = Motorbike.Brand.ToString();
            labelPriceData.Text = Motorbike.Price.ToString();
            labelHorsePowerData.Text = Motorbike.Price.ToString();
            labelMileageData.Text = Motorbike.Price.ToString();
            pictureBox.Image = Image.FromFile($@"Pictures\{Motorbike.Picture}");

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }
    }
}
