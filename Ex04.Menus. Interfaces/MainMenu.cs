namespace Ex04.Menus.Interfaces
{
    public class MainMenu
    {
        private readonly SubMenuItem r_MainMenu;

        public MainMenu(string i_MainMenuTitle)
        {
            r_MainMenu = new SubMenuItem(i_MainMenuTitle, true);
        }

        public void AddMenuItem(string i_MainMenuItemTitle)
        {
            r_MainMenu.AddMenuItem(i_MainMenuItemTitle);
        }
       
        public void Show()
        {
            r_MainMenu.Show();
        }
    }
}

