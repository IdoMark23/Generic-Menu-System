using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex04.Menus.Interfaces
{
    internal class Menu
    {
        private readonly string m_Title;
        private readonly List<MenuItem> m_MenuItems = new List<MenuItem>();

        public string Title
        {
            get { return m_Title; }
        }
        public List<MenuItem> SubMenuItems
        {
            get { return m_SubMenuItems; }
        }
    }
}
