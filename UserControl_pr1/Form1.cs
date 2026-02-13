using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UserControl_pr1.FolderforModel;

namespace UserControl_pr1
{
    public partial class MainForm : System.Windows.Forms.Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        public static Model1 DB = new Model1();
        List<Table_Motorbike> motorbikes = DB.Table_Motorbike.ToList();
        int AccNumber = 0;

        private void Loading()
        {
            userControlName1.Fill(motorbikes[AccNumber]);
            userControlName2.Fill(motorbikes[AccNumber+1]);
        }

        private void Loading(bool Incr)
        {
            if (Incr == true && motorbikes.Count > AccNumber + 2)
                AccNumber++;
            else if (Incr == false && 0 <= AccNumber - 1)
                AccNumber--;
            else
                return;
            Loading();
        }







        private void MainForm_Load(object sender, EventArgs e)
        {
            Loading();
        }

        private void buttonLeft_Click(object sender, EventArgs e)
        {
            Loading(true);
        }

        private void buttonRight_Click(object sender, EventArgs e)
        {
            Loading(false);
        }
    }
}
