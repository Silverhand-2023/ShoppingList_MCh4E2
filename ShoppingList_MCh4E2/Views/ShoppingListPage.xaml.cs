using ShoppingList_MCh4E2.ViewModels;

namespace ShoppingList_MCh4E2.Views;

public partial class ShoppingListPage : ContentPage
{
    private ShoppingListViewModel ViewModel { get; set; }
    public ShoppingListPage(ShoppingListViewModel viewModel)
	{
		InitializeComponent();
        ViewModel = viewModel;
		BindingContext = ViewModel;
	}
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await ViewModel.InitShoppingList();
    }
}