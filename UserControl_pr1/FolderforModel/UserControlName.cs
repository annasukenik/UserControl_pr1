using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace UserControl_pr1.FolderforModel
{
    public partial class UserControlName : UserControl
    {
        public UserControlName()
        {
            InitializeComponent();
        }
        public void Fill (Table_Motorbike motorbike)
        {
            labelIDData.Text = motorbike.ID.ToString();
            labelModelData.Text = motorbike.Model.ToString();
            labelBrandData.Text = motorbike.Brand.ToString();
            labelPriceData.Text = motorbike.Price.ToString();
            labelHorsepowerData.Text = motorbike.Horsepower.ToString();
            labelMileageData.Text = motorbike.Mileage.ToString();
            pictureBox1.Image = Image.FromFile($@"Pictures\{motorbike.Picture}");
        }
        private void UserControlName_Load(object sender, EventArgs e)
        {

        }
    }
}
