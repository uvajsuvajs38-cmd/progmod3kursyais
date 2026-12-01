using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Наследование_Увайс_5
{
    public class Driver
    {
        public void Drive(Car car)
        {
            MessageBox.Show("Driving a" + car.Model);
        }
    }
}
