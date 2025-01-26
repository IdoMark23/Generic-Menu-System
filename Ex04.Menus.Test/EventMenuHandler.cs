using Ex04.Menus.Events;

namespace Ex04.Menus.Test
{
    internal class EventMenuHandler
    {
        private MainMenu m_MainMenuInterfaces;

        public EventMenuHandler(string i_Title)
        {
            m_MainMenuInterfaces = new MainMenu(i_Title);
        }

        public void InitializeEventsMenu()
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
            showVersionAction.GotSelected += showVersionAction_GotSelected;
            lettersAndVearsionMenu.AddMenuItem(showVersionAction);

            CountLowerCaseLetters countLowerCaseLetters = new CountLowerCaseLetters();
            ActionMenuItem countLowerCaseLettersAction = new ActionMenuItem("Count Lowercase Letters");
            countLowerCaseLettersAction.GotSelected += countLowerCaseLettersAction_GotSelected;
            lettersAndVearsionMenu.AddMenuItem(countLowerCaseLettersAction);

            //adding to time and date:
            ShowCurrTime showCurrTime = new ShowCurrTime();
            ActionMenuItem showCurrTimeAction = new ActionMenuItem("Show Current Time");
            showCurrTimeAction.GotSelected += showCurrTimeAction_GotSelected;
            timeAndDateMenu.AddMenuItem(showCurrTimeAction);

            ShowCurrDate showCurrDate = new ShowCurrDate();
            ActionMenuItem showCurrDateAction = new ActionMenuItem("Show Current Date");
            showCurrDateAction.GotSelected += ShowCurrDateAction_GotSelected;
            timeAndDateMenu.AddMenuItem(showCurrDateAction);
        }

        private void ShowCurrDateAction_GotSelected(MenuItem i_Item)
        {
            AvailableMenuMethods.ShowCurrDate(i_Item);
        }

        private void showCurrTimeAction_GotSelected(MenuItem i_Item)
        {
           AvailableMenuMethods.ShowCurrTime(i_Item);
        }

        private void countLowerCaseLettersAction_GotSelected(MenuItem i_Item)
        {
            AvailableMenuMethods.CountLowerCase(i_Item);
        }

        private void showVersionAction_GotSelected(MenuItem i_Item)
        {
            AvailableMenuMethods.ShowVersion(i_Item);
        }

        public void Show()
        {
            m_MainMenuInterfaces.Show();
        }
    }
}
