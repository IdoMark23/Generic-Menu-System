using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex04.Menus.Interfaces
{
    internal class MenuItem : IMenuItem
    {
        private string m_Name;
        private int m_Depth;
        private List<MenuItem> m_MenuItems = new List<MenuItem>();
        private Action m_Action; // pointer to function

        public MenuItem(string i_Name, Action i_Action, int i_Depth)
        {
            m_Name = i_Name;
            m_Action = i_Action;
            m_Depth = i_Depth;
        }

        public void Execute()
        {
            m_Action?.Invoke();
        }
    }
}
