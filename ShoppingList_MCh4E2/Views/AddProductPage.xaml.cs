using ShoppingList_MCh4E2.ViewModels;

namespace ShoppingList_MCh4E2.Views;

public partial class AddProductPage : ContentPage
{
    public AddProductViewModel ViewModel { get; set; }
	public AddProductPage(AddProductViewModel viewModel)
	{
		InitializeComponent();
        ViewModel = viewModel;
		BindingContext = viewModel;
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await ViewModel.InitCategoryPresets();
    }
}