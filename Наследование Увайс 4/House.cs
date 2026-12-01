using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Наследование_Увайс_4
{
    public class House
    {
        private Room livingRoom;
        private Room bedroom;

        public House()
        {
            livingRoom = new Room { Name = "Living Room" };
            bedroom = new Room { Name = "Bedroom" };
        }
        public string GetRoomslnfo()
        {
            return livingRoom.Name + "," + bedroom.Name;
        }
    }
}
