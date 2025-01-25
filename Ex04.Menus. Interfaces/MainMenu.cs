namespace Ex04.Menus.Interfaces
{
    public class MainMenu
    {
        private readonly SubMenuItem r_MainMenu;

        public MainMenu(string i_MainMenuTitle)
        {
            r_MainMenu = new SubMenuItem(i_MainMenuTitle, true);
        }

        public void AddMenuItem(MenuItem i_MainMenuItem)
        {
            r_MainMenu.AddMenuItem(i_MainMenuItem);
        }
       
        public void Show()
        {
            r_MainMenu.Show();
        }
    }
}

