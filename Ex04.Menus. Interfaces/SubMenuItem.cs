using System;
using System.Collections.Generic;

namespace Ex04.Menus.Interfaces
{
    internal class SubMenuItem : MenuItem
    {
        private readonly Dictionary<int, MenuItem> r_SubMenuItems = new Dictionary<int, MenuItem>();
        private readonly bool r_isMainMenu;

        public SubMenuItem(string i_SubMenuItemTitle, bool i_IsMainMenu = false) : base(i_SubMenuItemTitle)
        {
            r_isMainMenu = i_IsMainMenu;
        }

        public void AddMenuItem(string i_SubMenuItemTitle)
        {
            if(i_SubMenuItemTitle != null)
            {
                r_SubMenuItems.Add(r_SubMenuItems.Count + 1, new MenuItem(i_SubMenuItemTitle));
            }
            else
            {
                throw new ArgumentException("New menu item must have a title.");
            }
        }

        private void displaySubMenu()
        {
            Console.Clear();
            Console.WriteLine("** {0} **", ItemTitle);
            string TitleSeperator = new string('-', ItemTitle.Length + 6); 
            Console.WriteLine(TitleSeperator);

            foreach (KeyValuePair<int, MenuItem> dictionaryItem in r_SubMenuItems)
            {
                Console.WriteLine("{0}. {1}", dictionaryItem.Key, dictionaryItem.Value);
            }

            string exitOrBack = r_isMainMenu ? "Exit" : "Back";
            Console.WriteLine("0. {0}", exitOrBack);
        }

        private int getUsersMenuSelection()
        {
            int userSelection;
            string userInput = Console.ReadLine();

            if (!int.TryParse(userInput, out userSelection))
            {
                throw new FormatException("Input is not valid. Please enter a number corresponding to one of the menu options.");
            }
            else if (userSelection < 0 || userSelection > r_SubMenuItems.Count)
            {
                throw new FormatException($"Input is not valid. Please enter a number corresponding to one of the menu options (0 - {r_SubMenuItems.Count}).");
            }

            return userSelection;
        }

        public void Show()
        { 
            bool ExitCurrentSubMenu = false;

            while (!ExitCurrentSubMenu)
            {
                try
                {
                    displaySubMenu();
                    int userSelection = getUsersMenuSelection();
                    if( userSelection == 0)
                    {
                        ExitCurrentSubMenu = true;
                    }
                    else
                    {
                        MenuItem currentMenuItem = r_SubMenuItems[userSelection];

                        if(currentMenuItem is SubMenuItem)
                        {
                            SubMenuItem currentSubMenuItem = (SubMenuItem)currentMenuItem;
                            currentSubMenuItem.Show();
                        }
                        else if(currentMenuItem is ActionMenuItem)
                        {
                            ActionMenuItem currentActionMenuItem = (ActionMenuItem)currentMenuItem;
                            currentActionMenuItem.NotifyListeners();
                        }
                    } 
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
    }
}
