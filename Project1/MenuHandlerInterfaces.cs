using Ex04.Menus.Interfaces;

namespace Ex04.Menus.Test
{
  
    internal class MenuHandlerInterfaces
    {
        private MainMenu m_MainMenuInterfaces;

        public MenuHandlerInterfaces(string i_Title)
        {
            m_MainMenuInterfaces = new MainMenu(i_Title);
        }

        public void CreateInterfacesMenu()
        {
           
        }

        public void Show()
        {
            m_MainMenuInterfaces.Show();
        }
    }
}
