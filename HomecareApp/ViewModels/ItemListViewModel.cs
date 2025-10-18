namespace HomecareApp.ViewModels
{
    public class ItemListViewModel
    {
        public IEnumerable<object> Items { get; set; }
        public string CurrentViewName { get; set; }

        public ItemListViewModel(IEnumerable<object> items, string currentViewName)
        {
            Items = items;
            CurrentViewName = currentViewName;
        }
    }
}