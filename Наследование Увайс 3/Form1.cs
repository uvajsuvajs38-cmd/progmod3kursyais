using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Наследование_Увайс_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonAddDeportament_Click(object sender, EventArgs e)
        {
            Deportament deportament = new Deportament { Name = "HR" };

            Company company = new Company();
            company.Deportament = deportament;

            MessageBox.Show("Deportament added:" + company.Deportament.Name);
        }
    }
}
