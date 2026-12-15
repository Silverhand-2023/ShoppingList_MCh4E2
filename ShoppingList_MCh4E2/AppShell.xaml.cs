using ShoppingList_MCh4E2.Views;

namespace ShoppingList_MCh4E2
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(AddProductPage), typeof(AddProductPage));
        }
    }
}
