using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public  Form1()
        {
            InitializeComponent();
        }
        private Battle batle = new Battle();
        private void buttonShow_Click(object sender, EventArgs e)
        {
            labelResult.Text = "Урон:" + batle.CalculateDamage(new Sword());
        }

        private void buttonBow_Click(object sender, EventArgs e)
        {
            labelResult.Text = "Урон:" + batle.CalculateDamage(new Bow());
        }
    }
}
