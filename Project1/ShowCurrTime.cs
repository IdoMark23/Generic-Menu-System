
using System;
using Ex04.Menus.Interfaces;

namespace Ex04.Menus.Test
{
    internal class ShowCurrTime : ISelectedListener
    {
        void ISelectedListener.ExecuteSelectedMenuItem() 
        {
            Console.WriteLine($"The time is: {DateTime.Now.ToString("HH:mm:ss")}");
        }
    }
}
