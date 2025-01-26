using System;
using Ex04.Menus.Interfaces;

namespace Ex04.Menus.Test
{
    internal class CountLowerCaseLetters : ISelectedListener
    {
        void ISelectedListener.ExecuteSelectedMenuItem() 
        {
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
    }
}
