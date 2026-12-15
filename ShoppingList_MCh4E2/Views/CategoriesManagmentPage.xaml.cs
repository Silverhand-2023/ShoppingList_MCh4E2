using ShoppingList_MCh4E2.ViewModels;

namespace ShoppingList_MCh4E2.Views;

public partial class CategoriesManagmentPage : ContentPage
{
	public CategoriesManagmentViewModel ViewModel { get; set; }
	public CategoriesManagmentPage(CategoriesManagmentViewModel viewModel)
	{
        InitializeComponent();
		ViewModel = viewModel;
		BindingContext = ViewModel;
	}
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await ViewModel.InitCategoryPresets();
    }
}