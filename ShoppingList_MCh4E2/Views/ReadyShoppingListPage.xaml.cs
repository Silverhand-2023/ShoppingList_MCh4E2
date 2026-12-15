using ShoppingList_MCh4E2.ViewModels;
using ShoppingList_MCh4E2.Models;

namespace ShoppingList_MCh4E2.Views;

public partial class ReadyShoppingListPage : ContentPage
{
	public ReadyShoppingListViewModel ViewModel { get; set; }
	public ReadyShoppingListPage(ReadyShoppingListViewModel viewModel, ShoppingListViewModel shoppingListViewModel)
	{
		InitializeComponent();
        ViewModel = viewModel;
		BindingContext = ViewModel;
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        ViewModel.ClearGeneratedList();
    }

    private void IsPurchased_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        Product product = (Product)((CheckBox)sender).BindingContext;
        ViewModel.ChangeIsPurchasedStatus(product, e.Value);
    }
}