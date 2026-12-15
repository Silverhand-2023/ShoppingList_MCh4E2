
using ShoppingList_MCh4E2.Constants;
using ShoppingList_MCh4E2.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace ShoppingList_MCh4E2.ViewModels
{
    public class CategoriesManagmentViewModel : INotifyPropertyChanged
    {
        public string PageTitleText => "Zarządzaj swoimi kategoriami";
        public string CategoryNamePlaceholderText => "Nazwa kategorii";
        public string AddCategoryButtonText => "Dodaj";
        public string DefaultCategoriesHeadingText => "Domyślne kategorie:";
        public string CustomCategoriesHeadingText => "Twoje kategorie:";
        public string RemoveCategoryButtonText => "Usuń";
        public string EmptyViewText => "Brak";

        public event PropertyChangedEventHandler? PropertyChanged;

        public List<string> DefaultCategories { get; } = DefaultCategoriesConstants.DefaultCategories;
        public ObservableCollection<string> Categories { get; set; } = new ObservableCollection<string>();

        public string newCategory = "";
        public string NewCategory
        {
            get => newCategory;
            set
            {
                newCategory = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(newCategory));
            }
        }

        public ICommand AddCategoryCommand { get; set; }
        public ICommand RemoveCategoryCommand { get; set; }

        public FileService FileService { set; get; }

        public CategoriesManagmentViewModel(FileService fileService)
        {
            FileService = fileService;
            AddCategoryCommand = new Command(AddCategory);
            RemoveCategoryCommand = new Command<string>(RemoveCategory);
        }

        public async Task InitCategoryPresets()
        {
            List<string> tempList = await FileService.LoadCategoryPresets();

            Categories.Clear();

            foreach (var category in tempList)
            {
                Categories.Add(category);
            }
        }

        public void AddCategory()
        {
            if (string.IsNullOrWhiteSpace(NewCategory))
            {
                Shell.Current.DisplayAlertAsync("Błąd", "Nazwa kategorii nie może być pusta", "Ok");
                return;
            }

            if (NewCategory.Length < 3 || NewCategory.Length > 20)
            {
                Shell.Current.DisplayAlertAsync("Błąd", "Długość nazwy kategorii musi być w przedziale od 3 do 20 znaków", "Ok");
                return;
            }

            Categories.Add(NewCategory);

            Save();

            NewCategory = "";
        }

        public void RemoveCategory(string category)
        {
            Categories.Remove(category);

            Save();
        }

        public void Save()
        {
            FileService.SaveCategoryPresets(Categories.ToList());
        }
    }
}
