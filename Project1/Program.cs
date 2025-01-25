using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex04.Menus.Test
{
    public class Program
    {
        static void Main()
        {
            InterfacesMenuHandler interfaceMenu = new InterfacesMenuHandler("Interfaces Main Menu");
            interfaceMenu.InitializeInterfacesMenu();
            interfaceMenu.Show();

            EventMenuHandler eventMenu = new EventMenuHandler("Event Main Menu");
            eventMenu.InitializeEventsMenu();
            eventMenu.Show();
        }
    }
}
