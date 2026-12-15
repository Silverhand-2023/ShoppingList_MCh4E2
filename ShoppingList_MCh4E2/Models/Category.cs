using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ShoppingList_MCh4E2.Models
{
    public class Category
    {
        public string Name { get; set; }
        public ObservableCollection<Product> Products { get; set; } = new ObservableCollection<Product>();

        public Category(string name, List<Product> products)
        {
            Name = name;
            foreach (Product product in products)
            {
                Products.Add(product);
            }
        }

        public Category(string name, Product product)
        {
            Name = name;
            Products.Add(product);
        }

    }
}
