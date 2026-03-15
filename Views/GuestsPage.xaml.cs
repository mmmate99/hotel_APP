using System.Windows;
using System.Windows.Controls;
using HotelApp.Models;

namespace HotelApp.Views;

public partial class GuestsPage : Page
{
    private List<Guest> _all = [];

    public GuestsPage()
    {
        InitializeComponent();
        LoadData();
    }

    private void LoadData()
    {
        _all = MainWindow.Db.GetAllGuests();
        ApplySearch();
        TxtStats.Text = $"{_all.Count} vendég nyilvántartva";
    }

    private void ApplySearch()
    {
        if (GuestGrid == null) return;
        var q = TxtSearch?.Text?.ToLower() ?? "";
        GuestGrid.ItemsSource = string.IsNullOrWhiteSpace(q)
            ? _all
            : _all.Where(g => g.FullName.ToLower().Contains(q)
                           || g.Email.ToLower().Contains(q)
                           || g.Phone.Contains(q)
                           || g.IdNumber.ToLower().Contains(q)).ToList();
    }

    private void TxtSearch_Changed(object sender, TextChangedEventArgs e) => ApplySearch();

    private void GuestGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        bool sel = GuestGrid.SelectedItem != null;
        BtnEdit.IsEnabled = sel;
        BtnDelete.IsEnabled = sel;
    }

    private void AddGuest_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new GuestDialog(new Guest()) { Owner = Window.GetWindow(this) };
        if (dlg.ShowDialog() == true) { MainWindow.Db.SaveGuest(dlg.Guest); LoadData(); }
    }

    private void EditGuest_Click(object sender, RoutedEventArgs e)
    {
        if (GuestGrid.SelectedItem is not Guest g) return;
        var dlg = new GuestDialog(g) { Owner = Window.GetWindow(this) };
        if (dlg.ShowDialog() == true) { MainWindow.Db.SaveGuest(dlg.Guest); LoadData(); }
    }

    private void DeleteGuest_Click(object sender, RoutedEventArgs e)
    {
        if (GuestGrid.SelectedItem is not Guest g) return;
        if (MessageBox.Show($"Biztosan törli {g.FullName} vendéget?", "Törlés",
            MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
        {
            MainWindow.Db.DeleteGuest(g.Id);
            LoadData();
        }
    }
}