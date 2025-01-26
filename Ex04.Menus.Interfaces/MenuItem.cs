namespace Ex04.Menus.Interfaces
{
    public class MenuItem
    {
        private readonly string r_ItemTitle;

        public string ItemTitle
        {
            get { return r_ItemTitle; }
        }

        public MenuItem(string i_Name)
        {
            r_ItemTitle = i_Name;
        }
    }
}
