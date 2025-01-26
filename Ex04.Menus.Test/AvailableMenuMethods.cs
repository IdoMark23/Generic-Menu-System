using System;
using Ex04.Menus.Events;

namespace Ex04.Menus.Test
{
    internal class AvailableMenuMethods
    {
        public static void CountLowerCase(MenuItem i_MenuItem)
        {
            Console.WriteLine("You about to use the menu item :{0}", i_MenuItem.ItemTitle);

            bool methodEnded = false;

            while (!methodEnded)
            {
                Console.WriteLine("Please enter a sentence:");
                string input = Console.ReadLine();

                if (!string.IsNullOrEmpty(input))
                {
                    int lowerCaseCount = 0;

                    foreach (char c in input)
                    {
                        if (char.IsLower(c))
                        {
                            lowerCaseCount++;
                        }
                    }

                    Console.WriteLine($"The number of lowercase letters in the sentence is: {lowerCaseCount}");
                    methodEnded = true;
                }
                else
                {
                    Console.WriteLine("You entered an empty sentence. Please try again.");
                }
            }

            return;
        }
        public static void ShowCurrDate(MenuItem i_MenuItem) 
        {
            Console.WriteLine("You about to use the menu item :{0}", i_MenuItem.ItemTitle);
            Console.WriteLine($"Current date is {DateTime.Now.ToString("dd/MM/yyyy")}");
        }
        public static void ShowCurrTime(MenuItem i_MenuItem) 
        {
            Console.WriteLine("You about to use the menu item :{0}", i_MenuItem.ItemTitle);
            Console.WriteLine($"The time is: {DateTime.Now.ToString("HH:mm:ss")}");
        }
        public static void ShowVersion(MenuItem i_MenuItem) 
        {
            Console.WriteLine("You about to use the menu item :{0}", i_MenuItem.ItemTitle);
            Console.WriteLine("App Version: 25.1.4.5480");
        }
    }
}

