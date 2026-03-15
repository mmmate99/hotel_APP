using System.Windows;
using System.Windows.Controls;
using HotelApp.Models;

namespace HotelApp.Views;

public partial class RoomsPage : Page
{
    private List<Room> _allRooms = [];

    public RoomsPage()
    {
        InitializeComponent();
        LoadData();
    }

    private void LoadData()
    {
        _allRooms = MainWindow.Db.GetAllRooms();
        ApplyFilter();
        int free = _allRooms.Count(r => r.IsAvailable);
        TxtStats.Text = $"{_allRooms.Count} szoba összesen · {free} szabad · {_allRooms.Count - free} foglalt";
    }

    private void ApplyFilter()
    {
        if (RoomGrid == null) return;
        IEnumerable<Room> filtered = _allRooms;
        if (FilterFree?.IsChecked == true) filtered = filtered.Where(r => r.IsAvailable);
        if (FilterBusy?.IsChecked == true) filtered = filtered.Where(r => !r.IsAvailable);
        RoomGrid.ItemsSource = filtered.ToList();
    }

    private void Filter_Changed(object sender, RoutedEventArgs e) => ApplyFilter();

    private void RoomGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        bool sel = RoomGrid.SelectedItem != null;
        BtnEdit.IsEnabled = sel;
        BtnDelete.IsEnabled = sel;
    }

    private void AddRoom_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new RoomDialog(new Room()) { Owner = Window.GetWindow(this) };
        if (dlg.ShowDialog() == true) { MainWindow.Db.SaveRoom(dlg.Room); LoadData(); }
    }

    private void EditRoom_Click(object sender, RoutedEventArgs e)
    {
        if (RoomGrid.SelectedItem is not Room r) return;
        var dlg = new RoomDialog(r) { Owner = Window.GetWindow(this) };
        if (dlg.ShowDialog() == true) { MainWindow.Db.SaveRoom(dlg.Room); LoadData(); }
    }

    private void DeleteRoom_Click(object sender, RoutedEventArgs e)
    {
        if (RoomGrid.SelectedItem is not Room r) return;
        if (MessageBox.Show($"Biztosan törli a(z) {r.RoomNumber} számú szobát?", "Törlés megerősítése",
            MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
        {
            MainWindow.Db.DeleteRoom(r.Id);
            LoadData();
        }
    }
}