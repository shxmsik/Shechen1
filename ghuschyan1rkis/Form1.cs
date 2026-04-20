using Shechen1.DB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Shechen1
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public static Model1 DB = new Model1();
        List<Table_Motorbike> Motorbikes = DB.Table_Motorbike.ToList();
        int AccNumber = 0;

        private void Loading()
        {
            userControl21.Fill(Motorbikes[AccNumber]);
            userControl22.Fill(Motorbikes[AccNumber +1]);
        }
        private void Loading(bool Incr)
        {
            if (Incr == true && Motorbikes.Count > AccNumber + 2)
            {
                AccNumber++;
            }
            else if (Incr == false && 0 <= AccNumber - 1)
            {
                AccNumber--;
            }
            else
            {
                return;
            }
            Loading();
        }

        private void userControl21_Load(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Loading();
        }
        private void button1(object sender, EventArgs e)
        {
            Loading(true);
        }
        private void button2(object sender, EventArgs e)
        {
            Loading(false);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Loading(false);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Loading(true);
        }
    }
}
