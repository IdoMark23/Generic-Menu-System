using System;

namespace Ex04.Menus.Events
{
    public class ActionMenuItem : MenuItem
    {
        public event Action<MenuItem> GotSelected;

        public ActionMenuItem(string i_Title) : base(i_Title) { }

        public void ItemSelected() 
        {
            ONItemBeingSelected();
        }
        protected virtual void ONItemBeingSelected()
        {
            GotSelected?.Invoke(this);
        }
    }
}
