using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex04.Menus.Test
{
    internal class Program
    {
        static void Main()
        {
            MenuInterfacesHandler interfaceMenu = new MenuInterfacesHandler("Interfaces Main Menu");
            interfaceMenu.CreateInterfacesMenu();
            interfaceMenu.Show();
        }
    }
}
