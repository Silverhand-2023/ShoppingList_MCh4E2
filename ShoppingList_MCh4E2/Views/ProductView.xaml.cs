using ShoppingList_MCh4E2.Models;
using ShoppingList_MCh4E2.ViewModels;

namespace ShoppingList_MCh4E2.Views;

public partial class ProductView : ContentView
{
    public string IncreaseQuantityButtonText => "+";
    public string DecreaseQuantityButtonText => "-";
    public string OptionalProductText => "Opcjonalne";
    public string DeleteButtonText { get; } = "Usuñ";

	public static readonly BindableProperty ProductObjectProperty =
		BindableProperty.Create(
			nameof(ProductObject),
			typeof(Models.Product),
			typeof(ProductView),
			null
		);

    public static readonly BindableProperty ShoppingListViewModelProperty =
        BindableProperty.Create(
            nameof(ShoppingListViewModel),
            typeof(ShoppingListViewModel),
            typeof(ProductView)
        );

	public Product ProductObject 
	{ 
		get => (Product)GetValue(ProductObjectProperty);
		set => SetValue(ProductObjectProperty, value); 
	}
    public ShoppingListViewModel ShoppingListViewModel
    {
        get => (ShoppingListViewModel)GetValue(ShoppingListViewModelProperty);
        set => SetValue(ShoppingListViewModelProperty, value);
    }

    public decimal PreQuantity { get; set; }

    public ProductView()
	{
		InitializeComponent();
	}

    private void IsPurchased_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        ShoppingListViewModel.ChangeIsPurchasedStatus(ProductObject, e.Value);
    }

    private void IncreaseQuantity_Clicked(object sender, EventArgs e)
    {
        decimal quantity = ProductObject.Quantity + 1;
        ShoppingListViewModel.ChangeQunatity(ProductObject, quantity);
    }

    private void DecreaseQuantity_Clicked(object sender, EventArgs e)
    {
        decimal quantity = Math.Max(1, ProductObject.Quantity - 1);
        ShoppingListViewModel.ChangeQunatity(ProductObject, quantity);
    }

    private async void Quantity_Focused(object sender, FocusEventArgs e)
    {
        PreQuantity = ProductObject.Quantity;
    }

    private async void Quantity_Unfocused(object sender, FocusEventArgs e)
    {
        if(ProductObject.Quantity > 0)
        {
            ShoppingListViewModel.ChangeQunatity(ProductObject, ProductObject.Quantity);
        }
        else
        {
            await Shell.Current.DisplayAlertAsync("B³¹d", "Iloœæ musi byæ wiêksza od zera", "Ok");
            ProductObject.Quantity = PreQuantity;
        }

    }
}