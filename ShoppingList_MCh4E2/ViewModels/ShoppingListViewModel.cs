
using ShoppingList_MCh4E2.Models;
using ShoppingList_MCh4E2.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ShoppingList_MCh4E2.ViewModels
{
    public class ShoppingListViewModel
    {
        public string PageTitleText => "Lista zakupów";
        public string AddProductButtonText => "Dodaj produkt";
        public string ExportButtonText => "Eksportuj listę";
        public string ImportButtonText => "Importuj listę";
        public string EmptyViewText => "Twoja lista zakupów jest pusta";

        public ObservableCollection<Category> ShoppingList { get; set; }

        public ICommand RemoveProductCommand { set; get; }
        public ICommand GoToAddProduct { set; get; }
        public ICommand ExportCommand { get; }
        public ICommand ImportCommand { get; }
        public ICommand SaveCommand { set; get; }

        public FileService FileService { get; set; }
        public ShoppingListViewModel(FileService fileService)
        {
            FileService = fileService;
            ShoppingList = new();
            RemoveProductCommand = new Command<Product>(RemoveProductFromShoppingList);
            GoToAddProduct = new Command(async() => await GoToAddProductAsync());
            ExportCommand = new Command(async () => await ExportShoppingListAsync());
            ImportCommand = new Command(async () => await ImportShoppingListAsync());
            SaveCommand = new Command(Save);
        }

        public async Task InitShoppingList() 
        {
            ShoppingList.Clear();

            List<Category> tempList = await FileService.LoadShoppingList();

            foreach (var category in tempList)
            {
                ShoppingList.Add(category);
            }
        }

        public void RemoveProductFromShoppingList(Product product)
        {
            foreach (var category in ShoppingList)
            {
                if (category.Products.Contains(product))
                {
                    category.Products.Remove(product);
                    if(category.Products.Count == 0)
                    {
                        ShoppingList.Remove(category);
                    }
                    break;
                }

            }
            Save();
        }

        public void AddProductToShoppingList(string category, Product product)
        {
            bool isCategoryExists = false;
            foreach(var _category in ShoppingList)
            {
                if(category == _category.Name)
                {
                    isCategoryExists = true;
                    _category.Products.Insert(0, product);
                    break;
                }
            }

            if (!isCategoryExists) 
            {
                ShoppingList.Add(new Category(category, product));
            }

            Save();
        }

        public void Save()
        {
            FileService.SaveShoppingList(ShoppingList.ToList());
        }

        public async Task GoToAddProductAsync()
        {
            await Shell.Current.GoToAsync(nameof(Views.AddProductPage));
        }

        private async Task ExportShoppingListAsync()
        {
            await FileService.ExportShoppingList(ShoppingList.ToList());
        }

        private async Task ImportShoppingListAsync()
        {
            List<Category> tempList = await FileService.ImportShoppingList();

            if(tempList is null)
            {
                return;
            }

            int amountOfProduct = 0;
            foreach (var category in tempList)
            {
                amountOfProduct += category.Products.Count;
            }

            if (!await Shell.Current.DisplayAlertAsync("Czy importować",
                $"Lista zakupow ktora chcesz zaimportowac posiada {amountOfProduct} produktów. " +
                $"Czy chcesz ją zaimportować? " +
                $"UWAGA obecna lista zakupów zostanie zastąpiona nową. " +
                $"Jeżeli chcesz zachować aktualną listę, najpierw ją wyeksportuj.", 
                "Tak",
                "Nie"))
            {
                return;
            }

            ShoppingList.Clear();

            foreach (var category in tempList)
            {
                ShoppingList.Add(category);
            }

            Save();
        }

        public void ChangeIsPurchasedStatus(Product product, bool newValue)
        {
            if (product.IsPurchased == newValue)
                return;

            product.IsPurchased = newValue;
            foreach (var category in ShoppingList)
            {
                int productIndex = category.Products.IndexOf(product);
                if (productIndex != -1)
                {
                    if (product.IsPurchased)
                    {
                        category.Products.Move(productIndex, category.Products.Count - 1);
                    }
                    else
                    {
                        category.Products.Move(productIndex, 0);
                    }

                    break;
                }
            }
            Save();
        }

        public void ChangeQunatity(Product product, decimal newValue)
        {
            product.Quantity = newValue;
            Save();
        }
    }
}
