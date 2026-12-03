using System.Windows;
using System.Windows.Controls;

namespace CyberClubManager;

public partial class MainWindow : Window
{
    private readonly Stack<(TabItem Tab, string Search)> history = new();

    public MainWindow()
    {
        InitializeComponent();
        UserText.Text = CurrentUser.FullName;
        RoleText.Text = CurrentUser.RoleTitle;

        if (!CurrentUser.IsUser)
        {
            AddTab("Главная", "home", new DashboardPage());
        }
        if (CurrentUser.IsAdmin)
        {
            AddTab("Пользователи", "users", new CrudPage(PageConfigs.Users()));
        }
        AddTab("Компьютеры", "computers", new CrudPage(PageConfigs.Computers(CurrentUser.IsAdmin)));
        AddTab("Тарифы", "tariffs", new CrudPage(PageConfigs.Tariffs(CurrentUser.IsAdmin)));
        AddTab("Товары", "products", new CrudPage(PageConfigs.Products(!CurrentUser.IsUser)));
        AddTab(CurrentUser.IsUser ? "Мои заказы" : "Заказы", "orders", new CrudPage(PageConfigs.Orders()));
        AddTab(CurrentUser.IsUser ? "Мои сеансы" : "Сеансы", "sessions", new CrudPage(PageConfigs.Sessions()));
        if (CurrentUser.IsAdmin)
        {
            AddTab("Журнал действий", "audit", new CrudPage(PageConfigs.AuditLog()));
        }
        if (!CurrentUser.IsUser)
        {
            AddTab("Отчёты", "reports", new ReportsPage());
        }
        AddTab("Личный кабинет", "profile", new ProfilePage());
    }

    private void AddTab(string header, string key, UserControl content)
    {
        Tabs.Items.Add(new TabItem { Header = header, Tag = key, Content = content });
    }

    public void RefreshHeader()
    {
        UserText.Text = CurrentUser.FullName;
    }

    public void NavigateTo(string key, string search)
    {
        TabItem? target = Tabs.Items.OfType<TabItem>().FirstOrDefault(t => (string?)t.Tag == key);
        if (target == null)
        {
            return;
        }
        if (Tabs.SelectedItem is TabItem current)
        {
            string currentSearch = current.Content is CrudPage currentPage ? currentPage.SearchText : "";
            history.Push((current, currentSearch));
        }
        Tabs.SelectedItem = target;
        if (target.Content is CrudPage page)
        {
            page.ShowSearch(search, true);
        }
        UpdateBackButton();
    }

    public void GoBack()
    {
        if (history.Count == 0)
        {
            return;
        }
        var previous = history.Pop();
        Tabs.SelectedItem = previous.Tab;
        if (previous.Tab.Content is CrudPage page)
        {
            page.ShowSearch(previous.Search, false);
        }
        UpdateBackButton();
    }

    private void UpdateBackButton()
    {
        BackButton.Visibility = history.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void Back_Click(object sender, RoutedEventArgs e)
    {
        GoBack();
    }

    private void Logout_Click(object sender, RoutedEventArgs e)
    {
        Audit.Write("LOGOUT", "users", "Выход из системы");
        CurrentUser.Clear();
        new LoginWindow().Show();
        Close();
    }
}