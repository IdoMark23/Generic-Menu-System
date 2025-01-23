
using System;
using Ex04.Menus.Interfaces;

namespace Ex04.Menus.Test
{
    internal class ShowCurrDate : ISelectedListener
    {
        void ISelectedListener.ExecuteSelectedMenuItem() 
        {
            Console.WriteLine($"Current date is {DateTime.Now.ToString("dd/MM/yyyy")}");
        }
    }
}
