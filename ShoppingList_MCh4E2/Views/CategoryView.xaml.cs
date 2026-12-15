using ShoppingList_MCh4E2.Models;
using ShoppingList_MCh4E2.ViewModels;

namespace ShoppingList_MCh4E2.Views;

public partial class CategoryView : ContentView
{
    public string CollapseButtonText => "Zwiń";
    public string ExpandButtonText => "Rozwiń";

    public static readonly BindableProperty CategoryObjectProperty =
        BindableProperty.Create(
            nameof(CategoryObject),
            typeof(Category),
            typeof(CategoryView)
        );

    public static readonly BindableProperty ShoppingListViewModelProperty =
        BindableProperty.Create(
            nameof(ShoppingListViewModel),
            typeof(ShoppingListViewModel),
            typeof(CategoryView)
        );


    public Category CategoryObject
    {
        get => (Category)GetValue(CategoryObjectProperty);
        set => SetValue(CategoryObjectProperty, value);
    }

    public ShoppingListViewModel ShoppingListViewModel
    {
        get => (ShoppingListViewModel)GetValue(ShoppingListViewModelProperty);
        set => SetValue(ShoppingListViewModelProperty, value);
    }

    public CategoryView()
    {
        InitializeComponent();
    }

    private void ToggleExpanded_Clicked(object sender, EventArgs e)
    {
        CategoryObject.IsExpanded = !CategoryObject.IsExpanded;
    }
}