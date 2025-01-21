using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex04.Menus.Interfaces
{
    internal class MenuItem : IMenuItemAction
    {
        string m_NameOfItem;
        bool m_Ismenu;

        public MenuItem(string title)
        {
            m_NameOfItem = title;
        }

        public void Show()
        {
            Console.WriteLine($"** {Title} **");
            foreach(MenuItem menuItem in m_SubMenuItems) 
            {
                menuItem.Show();
            }
            Console.WriteLine("0. Back");
        }

        void IMenuAction.Execute()
        {

        }
    }
}
