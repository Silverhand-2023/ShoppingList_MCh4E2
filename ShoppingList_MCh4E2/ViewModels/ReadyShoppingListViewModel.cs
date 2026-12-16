using ShoppingList_MCh4E2.Models;
using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ShoppingList_MCh4E2.Constants;

namespace ShoppingList_MCh4E2.ViewModels
{
    public class ReadyShoppingListViewModel : INotifyPropertyChanged
    {
        public string PageTitleText => "Lista zakupów do sklepu";
        public string ShopPickerTitleText => "Wybierz sklep";
        public string GenerateListButtonText => "Generuj listę";
        public string EmptyListText => "Brak niekupionych produktów dla wybranego sklepu.";
        public string OptionalProductText => "Opcjonalne";

        public event PropertyChangedEventHandler? PropertyChanged;

        private string selectedShop;
        private bool isListGenerated;

        public List<string> Shops { get; set; } = DefaultShopsConstants.DefaultShops;

        public ObservableCollection<Product> ReadyProducts { get; } = new();
        public ICommand GenerateListCommand { get; }

        public string SelectedShop
        {
            get => selectedShop;
            set
            {
                if (selectedShop == value)
                    return;

                selectedShop = value;
                OnPropertyChanged();
            }
        }

        public bool IsListGenerated
        {
            get => isListGenerated;
            private set
            {
                if (isListGenerated == value)
                    return;

                isListGenerated = value;
                OnPropertyChanged();
            }
        }

        private ShoppingListViewModel ShoppingListViewModel { get; set; }

        public ReadyShoppingListViewModel(ShoppingListViewModel shoppingListViewModel)
        {
            ShoppingListViewModel = shoppingListViewModel;
            Shops.Insert(0, "Wszystkie sklepy");
            selectedShop = Shops[0];
            GenerateListCommand = new Command(GenerateList);
        }

        public void GenerateList()
        {
            ReadyProducts.Clear();


            foreach (Product product in ShoppingListViewModel.ShoppingList
                .SelectMany(category => category.Products)
                .Where(product => !product.IsPurchased)
                .Where(product => SelectedShop == "Wszystkie sklepy" ? true : SelectedShop == product.Shop))
            {
                ReadyProducts.Add(product);
            }

            IsListGenerated = true;
        }

        public void ChangeIsPurchasedStatus(Product product, bool isPurchased)
        {
            ShoppingListViewModel.ChangeIsPurchasedStatus(product, isPurchased);

            if (isPurchased)
                ReadyProducts.Remove(product);
        }

        public void ClearGeneratedList()
        {
            ReadyProducts.Clear();
            IsListGenerated = false;
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
