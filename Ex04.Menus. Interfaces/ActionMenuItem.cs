using System.Collections.Generic;

namespace Ex04.Menus.Interfaces
{
    public class ActionMenuItem : MenuItem
    {
        private readonly List<ISelectedListener> r_SelectedListeners;

        public ActionMenuItem(string i_Title) : base(i_Title)
        {
            r_SelectedListeners = new List<ISelectedListener>();
        }

        public void AddListener(ISelectedListener i_Listener)
        {
            r_SelectedListeners.Add(i_Listener);
        }

        public void RemoveListener(ISelectedListener i_Listener)
        {
            r_SelectedListeners.Remove(i_Listener);
        }

        public void NotifyListeners()
        {
            foreach (ISelectedListener listener in r_SelectedListeners)
            {
                listener.ExecuteSelectedMenuItem();
            }
        }
    }
}
