using System.Windows;
using System.Windows.Controls;
using ChudoObuv.Data;
using ChudoObuv.Models;
using ChudoObuv.Services;

namespace ChudoObuv.Views;

public partial class CatalogView : UserControl, IScreen
{
    private const string AllCategoriesText = "Все категории";

    private List<CatalogItem> _allItems;

    public CatalogView()
    {
        InitializeComponent();
    }

    public string ScreenTitle
    {
        get { return "Каталог обуви"; }
    }

    public void OnShown()
    {
        ConfigureForCurrentUser();

        try
        {
            if (CategoryComboBox.Items.Count == 0)
            {
                FillCategories();
            }

            _allItems = CatalogRepository.GetCatalog();
        }
        catch (Exception ex)
        {
            Dialogs.ShowDatabaseError(ex);
            _allItems = new List<CatalogItem>();
        }

        ApplyFilters();
        UpdateCartButton();
    }

    private void ConfigureForCurrentUser()
    {
        UserAccount user = AppSession.CurrentUser;
        FilterPanel.Visibility = user.IsGuest ? Visibility.Collapsed : Visibility.Visible;
        ToolPanel.Visibility = user.IsGuest ? Visibility.Collapsed : Visibility.Visible;
        CartButton.Visibility = user.IsGuest ? Visibility.Collapsed : Visibility.Visible;
        OrdersButton.Visibility = user.IsStaff ? Visibility.Visible : Visibility.Collapsed;
    }

    private void FillCategories()
    {
        CategoryComboBox.Items.Add(AllCategoriesText);
        foreach (string name in CatalogRepository.GetCategoryNames())
        {
            CategoryComboBox.Items.Add(name);
        }

        CategoryComboBox.SelectedIndex = 0;
    }

    private void ApplyFilters()
    {
        if (_allItems == null)
        {
            return;
        }

        IEnumerable<CatalogItem> query = _allItems;
        if (!AppSession.CurrentUser.IsGuest)
        {
            string searchText = SearchTextBox.Text.Trim();
            if (searchText.Length > 0)
            {
                query = query.Where(item => item.MatchesSearch(searchText));
            }

            if (CategoryComboBox.SelectedIndex > 0)
            {
                string category = (string)CategoryComboBox.SelectedItem;
                query = query.Where(item => item.CategoryName == category);
            }

            if (SortComboBox.SelectedIndex == 1)
            {
                query = query.OrderBy(item => item.FinalPrice);
            }
            else if (SortComboBox.SelectedIndex == 2)
            {
                query = query.OrderByDescending(item => item.FinalPrice);
            }
        }

        List<CatalogItem> result = query.ToList();
        ProductListBox.ItemsSource = result;
        EmptyText.Visibility = result.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void UpdateCartButton()
    {
        int count = AppSession.Cart.Count;
        CartButton.Content = count > 0 ? $"Мой заказ ({count})" : "Мой заказ";
    }

    private void Filter_Changed(object sender, RoutedEventArgs e)
    {
        ApplyFilters();
    }

    private void ProductListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ProductListBox.SelectedItem is not CatalogItem item)
        {
            return;
        }

        ProductListBox.SelectedItem = null;
        MainWindow.Instance.Navigate(new ProductView(item));
    }

    private void CartButton_Click(object sender, RoutedEventArgs e)
    {
        MainWindow.Instance.Navigate(new CartView());
    }

    private void OrdersButton_Click(object sender, RoutedEventArgs e)
    {
        MainWindow.Instance.Navigate(new OrdersView());
    }
}
