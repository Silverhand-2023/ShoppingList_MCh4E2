using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ShoppingList_MCh4E2.Models
{
    public class Product : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public Product()
        {
            Name = "name";
            Quantity = 0;
            QuantityUnit = "quantityUnit";
            IsPurchased = false;
            IsOptional = false;
            Shop = "shop";
        }

        public Product(string name, decimal quantity, string quantityUnit, bool isPurchased, bool isOptional, string shop)
        {
            Name = name;
            Quantity = quantity;
            QuantityUnit = quantityUnit;
            IsPurchased = isPurchased;
            IsOptional = isOptional;
            Shop = shop;
        }

        public string Name { get; set; }

        private decimal quantity;
        public decimal Quantity 
        { 
            get => quantity; 
            set
            {
                quantity = value;
                OnPropertyChanged();
            }
        }
        public string QuantityUnit { get; set; }

        private bool isPurchased;
        public bool IsPurchased
        {
            get => isPurchased;
            set
            {
                isPurchased = value;
                OnPropertyChanged();
            }
        }
        public bool IsOptional { get; set; }
        public string Shop { get; set; }

        private void OnPropertyChanged([CallerMemberName] String propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
