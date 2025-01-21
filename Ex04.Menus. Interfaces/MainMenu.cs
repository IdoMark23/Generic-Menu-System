using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex04.Menus.Interfaces
{
    internal class MainMenu  
    {
        private readonly MenuItem m_RootMenu;

        public MainMenu(MenuItem rootMenu)
        {
            m_RootMenu = rootMenu;
        }

        public void Show()
        {
            Console.WriteLine($"** {m_RootMenu.Title} **");
            foreach (MenuItem menuItem in m_RootMenu.SubMenuItems)
            {
                menuItem.Show();
            }
            Console.WriteLine("0. Back");
        }
    }
}

