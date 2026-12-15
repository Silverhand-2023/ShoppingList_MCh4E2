using CommunityToolkit.Maui.Storage;
using ShoppingList_MCh4E2.Models;
using System.Diagnostics;
using System.Text;
using System.Xml.Linq;

namespace ShoppingList_MCh4E2.Services
{
    public class FileService
    {
        public FileService() { }

        public async Task<List<Category>> LoadShoppingList()
        {
            List<Category> result = new();
            string path = Path.Combine(FileSystem.AppDataDirectory, "shopping_list.xml");

            if(!File.Exists(path))
                return result;

            try
            {
                XDocument srcTree = XDocument.Load(path);
                IEnumerable<XElement> readElements = srcTree.Root.Elements();

                foreach (XElement element in readElements)
                {
                    result.Add(new Category(
                            element.Attribute("Name").Value,
                            element.Elements("Product").Select(product => new Product(
                                product.Element("Name").Value,
                                decimal.Parse(product.Element("Quantity").Value),
                                product.Element("QuantityUnit").Value,
                                bool.Parse(product.Element("IsPurchased").Value),
                                bool.Parse(product.Element("IsOptional").Value),
                                product.Element("Shop").Value))
                            .ToList()
                     ));
                }

            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Unable to load Shopping List: {ex.Message}");
                await Shell.Current.DisplayAlertAsync("Błąd", $"Nie udało się załadować listy zakupów", "OK");
            }

            return result;
        }


        public void SaveShoppingList(List<Category> shoppingList) 
        {
            string path = Path.Combine(FileSystem.AppDataDirectory, "shopping_list.xml");
            CreateShoppingListXMLFile(shoppingList).Save(path);
            Debug.WriteLine($"Shopping list has been saved in: {path}");
        }
        public async Task<List<Category>> LoadShoppingListFromStream(Stream stream)
        {
            List<Category> result = new();
            try
            {
                XDocument srcTree = XDocument.Load(stream);
                IEnumerable<XElement> readElements = srcTree.Root.Elements();

                foreach (XElement element in readElements)
                {
                    result.Add(new Category(
                            element.Attribute("Name").Value,
                            element.Elements("Product").Select(product => new Product(
                                product.Element("Name").Value,
                                decimal.Parse(product.Element("Quantity").Value),
                                product.Element("QuantityUnit").Value,
                                bool.Parse(product.Element("IsPurchased").Value),
                                bool.Parse(product.Element("IsOptional").Value),
                                product.Element("Shop").Value))
                            .ToList()
                     ));
                }

            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Unable to import Shopping List: {ex.Message}");
                await Shell.Current.DisplayAlertAsync("Błąd", $"Nie udało się zaimportować listy zakupów", "OK");
                return null;
            }

            return result;
        }


        public async Task<List<Category>> ImportShoppingList()
        {
            try
            {
                var result = await FilePicker.Default.PickAsync();
                if (result != null)
                {
                    if (result.FileName.EndsWith(".xml"))
                    {
                        using var stream = await result.OpenReadAsync();
                        return await LoadShoppingListFromStream(stream);
                    }
                    await Shell.Current.DisplayAlertAsync("Błąd", "Wybierz plik z formatem xml!", "Ok");
                    return null;
                }
                return null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Unable to import Shopping List: {ex.Message}");
                await Shell.Current.DisplayAlertAsync("Błąd", $"Nie udało się zaimportować listy zakupów", "OK");
                return null;
            }

        }
        public async Task ExportShoppingList(List<Category> shoppingList)
        {
            using var stream = new MemoryStream(Encoding.Default.GetBytes("Hello from the Community Toolkit!"));
            var fileSaverResult = await FileSaver.Default.SaveAsync($"Export lista zakupów.xml", stream);
            if (fileSaverResult.IsSuccessful)
            {
                CreateShoppingListXMLFile(shoppingList).Save(fileSaverResult.FilePath);
                await Shell.Current.DisplayAlertAsync("Sukces", "Wyeksportowano liste zakupów", "Ok");
            }
            else
            {
                await Shell.Current.DisplayAlertAsync("Błąd", "Nie wyeksportowano listy zakupów", "Ok");
            }
        }
        private static XDocument CreateShoppingListXMLFile(List<Category> shoppingList)
        {
            return new XDocument(
                new XElement("ShoppingList",
                    shoppingList.Select(category =>
                        new XElement("Category",
                            new XAttribute("Name", category.Name),
                            category.Products.Select(product =>
                                new XElement("Product",
                                    new XElement("Name", product.Name),
                                    new XElement("Quantity", product.Quantity.ToString()),
                                    new XElement("QuantityUnit", product.QuantityUnit),
                                    new XElement("IsPurchased", product.IsPurchased),
                                    new XElement("IsOptional", product.IsOptional),
                                    new XElement("Shop", product.Shop)
                                )
                            )
                        )
                    )
                )
            );
        }

        public async Task<List<string>> LoadCategoryPresets()
        {
            List<string> result = new();
            string path = Path.Combine(FileSystem.AppDataDirectory, "category_presets.xml");

            if (!File.Exists(path))
                return result;

            try
            {
                XDocument srcTree = XDocument.Load(path);
                IEnumerable<XElement> readElements = srcTree.Root.Elements();

                foreach (XElement element in readElements)
                {
                    result.Add(element.Attribute("Name").Value);
                }

            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Unable to load category presets: {ex.Message}");
                await Shell.Current.DisplayAlertAsync("Błąd", $"Nie udało się załadować kategorii", "OK");
            }

            return result;
        }

        public void SaveCategoryPresets(List<string> categories)
        {
            XDocument srcTree = new XDocument(
               new XElement("CategoriesPresets",
                   categories.Select(name =>
                       new XElement("Category",
                           new XAttribute("Name", name)
                           )
                       )
                   )
               );

            string path = Path.Combine(FileSystem.AppDataDirectory, "category_presets.xml");
            srcTree.Save(path);
            Debug.WriteLine($"Category presets has been saved in: {path}");
        }
    }
}
