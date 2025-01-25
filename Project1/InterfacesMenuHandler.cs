using Ex04.Menus.Interfaces;

namespace Ex04.Menus.Test
{
    internal class InterfacesMenuHandler
    {
        private MainMenu m_MainMenuInterfaces;

        public InterfacesMenuHandler(string i_Title)
        {
            m_MainMenuInterfaces = new MainMenu(i_Title);
        }

        public void InitializeInterfacesMenu()
        {
            //creating 2 sub menus
            bool notMainMenu = false;
            SubMenuItem lettersAndVearsionMenu = new SubMenuItem("Latters and Version", notMainMenu);
            SubMenuItem timeAndDateMenu = new SubMenuItem("Show Current Date/Time", notMainMenu);
            //adding to main menu
            m_MainMenuInterfaces.AddMenuItem(lettersAndVearsionMenu);
            m_MainMenuInterfaces.AddMenuItem(timeAndDateMenu);

            //adding to lettes and vesrion wanted options
            ShowVersion showVersion = new ShowVersion();
            ActionMenuItem showVersionAction = new ActionMenuItem("Show Version");
            showVersionAction.AddListener(showVersion);
            lettersAndVearsionMenu.AddMenuItem(showVersionAction);
            
            CountLowerCaseLetters countLowerCaseLetters = new CountLowerCaseLetters();
            ActionMenuItem countLowerCaseLettersAction = new ActionMenuItem("Count Lowercase Letters");
            countLowerCaseLettersAction.AddListener(countLowerCaseLetters);
            lettersAndVearsionMenu.AddMenuItem(countLowerCaseLettersAction);
            //adding to time and date:
            ShowCurrTime showCurrTime = new ShowCurrTime();
            ActionMenuItem showCurrTimeAction = new ActionMenuItem("Show Current Time");
            showCurrTimeAction.AddListener(showCurrTime);
            timeAndDateMenu.AddMenuItem(showCurrTimeAction);

            ShowCurrDate showCurrDate = new ShowCurrDate();
            ActionMenuItem showCurrDateAction = new ActionMenuItem("Show Current Date");
            showCurrDateAction.AddListener(showCurrDate);
            timeAndDateMenu.AddMenuItem (showCurrDateAction);
        }

        public void Show()
        {
            m_MainMenuInterfaces.Show();
        }
    }
}
