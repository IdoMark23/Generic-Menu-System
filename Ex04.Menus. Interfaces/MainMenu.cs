using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex04.Menus.Interfaces
{
    internal class MainMenu  
    {
        private string m_Title;
        private List<MenuItem> m_MenuItems = new List<MenuItem>();
        private int m_Depth = 0;
        MainMenu(string i_Ttitle) 
        {
            m_Title = i_Ttitle;
        }
        public void AddMenuItem(IMenuItem i_MenuItem)
        {
            m_MenuItems.Add(i_MenuItem as MenuItem);
        }

        public void Show()
        {

        }


    }
}

