using ShoppingList_MCh4E2.Constants;
using ShoppingList_MCh4E2.Models;
using ShoppingList_MCh4E2.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace ShoppingList_MCh4E2.ViewModels
{
    public class AddProductViewModel : INotifyPropertyChanged
    {
        public string PageTitleText => "Dodaj produkt";
        public string NameLabelText => "Nazwa:";
        public string QuantityLabelText => "Ilość:";
        public string UnitLabelText => "Jednostka:";
        public string OptionalLabelText => "Opcjonalny?:";
        public string CategoryLabelText => "Kategoria:";
        public string ShopLabelText => "Sklep:";
        public string AddProductButtonText => "Dodaj produkt";

        public event PropertyChangedEventHandler? PropertyChanged;

        public List<string> Categories { get; set; } = new();

        public List<string> QuantityUnits { get; } = [
            "l",
            "ml",
            "kg",
            "g",
            "szt",
            "opak"
        ];

        public List<string> Shops { get; } = DefaultShopsConstants.DefaultShops;

        private string name = "";
        public string Name
        {
            get => name;
            set
            {
                name = value;
                OnPropertyChanged();
            }
        }
        private string quantityString = "1";
        public string QuantityString
        {
            get => quantityString;
            set
            {
                quantityString = value;
                OnPropertyChanged();
            }
        }
        private string quantityUnit;
        public string QuantityUnit
        {
            get => quantityUnit;
            set
            {
                quantityUnit = value;
                OnPropertyChanged();
            }
        }
        private bool isOptional = false;
        public bool IsOptional
        {
            get => isOptional;
            set
            {
                isOptional = value;
                OnPropertyChanged();
            }
        }
        private string category;
        public string Category
        {
            get => category;
            set
            {
                category = value;
                OnPropertyChanged();
            }
        }
        private string shop;
        public string Shop
        {
            get => shop;
            set
            {
                shop = value;
                OnPropertyChanged();
            }
        }

        public ICommand AddProductCommand { set; get; }

        private ShoppingListViewModel ShoppingListViewModel { get; set; }
        private FileService FileService { get; set; }

        public AddProductViewModel(ShoppingListViewModel shoppingListViewModel, FileService fileService) 
        {
            ShoppingListViewModel = shoppingListViewModel;
            FileService = fileService;

            AddProductCommand = new Command(async() => await AddProduct());

            quantityUnit = QuantityUnits[0];
            Shops.Insert(0, "Brak");
            shop = Shops[0];
        }

        private void OnPropertyChanged([CallerMemberName] String propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public async Task InitCategoryPresets()
        {
            Categories.Clear();

            foreach(var category in DefaultCategoriesConstants.DefaultCategories)
            {
                Categories.Add(category);
            }

            category = Categories[0];

            List<string> tempList =  await FileService.LoadCategoryPresets();

            foreach (var category in tempList)
            {
                Categories.Add(category);
            }
        }

        public async Task AddProduct()
        {
            if (!await ValidateProduct())
                return;

            ShoppingListViewModel.AddProductToShoppingList(
                Category,
                new Product(Name, decimal.Parse(quantityString), QuantityUnit, false, IsOptional, Shop == "Brak" ? "" : Shop)
            );

            await Shell.Current.GoToAsync("..");
        }

        private async Task<bool> ValidateProduct()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                await Shell.Current.DisplayAlertAsync("Błąd", "Nazwa nie może być pusta.", "Ok");
                return false;
            }

            if(Name.Length < 3 || Name.Length > 20)
            {
                await Shell.Current.DisplayAlertAsync("Błąd", "Długość nazwy musi być w przedziale od 3 do 20 znaków.", "Ok");
                return false;
            }

            decimal quantity;

            if(!decimal.TryParse(QuantityString, out quantity) || quantity<= 0)
            {
                await Shell.Current.DisplayAlertAsync("Błąd", "Ilość musi być liczbą większą od zera.", "OK");
                return false;
            }

            return true;
        }
    }
}
