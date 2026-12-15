using ShoppingList_MCh4E2.ViewModels;

namespace ShoppingList_MCh4E2.Views;

public partial class ShoppingListPage : ContentPage
{
    private readonly ShoppingListViewModel viewModel;
	public ShoppingListPage(ShoppingListViewModel viewModel)
	{
		InitializeComponent();
        this.viewModel = viewModel;
		BindingContext = this.viewModel;
	}
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await viewModel.InitShoppingList();
    }
}