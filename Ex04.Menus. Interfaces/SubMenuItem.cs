using System;
using System.Collections.Generic;
using System.Runtime.Remoting.Lifetime;

namespace Ex04.Menus.Interfaces
{
    public class SubMenuItem : MenuItem
    {
        private readonly Dictionary<int, MenuItem> r_SubMenuItems = new Dictionary<int, MenuItem>();
        private readonly bool r_isMainMenu;

        public SubMenuItem(string i_SubMenuItemTitle, bool i_IsMainMenu = false) : base(i_SubMenuItemTitle)
        {
            r_isMainMenu = i_IsMainMenu;
        }

        public void AddMenuItem(MenuItem i_SubMenuItem)
        {
            if(i_SubMenuItem != null)
            {
                r_SubMenuItems.Add(r_SubMenuItems.Count + 1, i_SubMenuItem);
            }
            else
            {
                throw new ArgumentException("You must create Menu item.");
            }
        }

        private void displaySubMenu()
        {
            Console.WriteLine("** {0} **", ItemTitle);
            string TitleSeperator = new string('-', ItemTitle.Length + 6); 
            Console.WriteLine(TitleSeperator);

            foreach (KeyValuePair<int, MenuItem> dictionaryItem in r_SubMenuItems)
            {
                Console.WriteLine("{0}. {1}", dictionaryItem.Key, dictionaryItem.Value.ItemTitle);
            }

            string exitOrBack = r_isMainMenu ? "Exit" : "Back";
            Console.WriteLine("0. {0}", exitOrBack);
            Console.WriteLine($"Please enter your choice (1-{r_SubMenuItems.Count} or 0 to {exitOrBack})");
        }

        private int getUsersMenuSelection()
        {
            int userSelection;
            string userInput = Console.ReadLine();

            if (!int.TryParse(userInput, out userSelection))
            {
                throw new FormatException("Input is not valid. Please enter number.");
            }
            else if (userSelection < 0 || userSelection > r_SubMenuItems.Count)
            {
                throw new FormatException($"Input is not valid. Please enter a number in the next range: (0 - {r_SubMenuItems.Count}).");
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
                        Console.Clear();
                    }
                    else
                    {
                        MenuItem currentMenuItem = r_SubMenuItems[userSelection];

                        if(currentMenuItem is SubMenuItem)
                        {
                            SubMenuItem currentSubMenuItem = (SubMenuItem)currentMenuItem;
                            Console.Clear();
                            currentSubMenuItem.Show();
                        }
                        else if(currentMenuItem is ActionMenuItem)
                        {
                            ActionMenuItem currentActionMenuItem = (ActionMenuItem)currentMenuItem;
                            Console.Clear();
                            currentActionMenuItem.NotifyListeners();
                            Console.WriteLine(Environment.NewLine);
                        }
                    } 
                }
                catch (Exception ex)
                {
                    Console.Clear();
                    Console.WriteLine(ex.Message);
                    Console.WriteLine(Environment.NewLine);
                }
            }
        }
    }
}
