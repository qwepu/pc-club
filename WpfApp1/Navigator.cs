using System.Windows;

namespace CyberClubManager;

public static class Navigator
{
    private static MainWindow? Main => Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();

    public static bool IsAvailable(string tab)
    {
        return tab != "users" || CurrentUser.IsAdmin;
    }

    public static void Open(string tab, string search)
    {
        Main?.NavigateTo(tab, search);
    }

    public static void Back()
    {
        Main?.GoBack();
    }
}