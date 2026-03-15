using System.Windows;
using System.Windows.Controls;
using HotelApp.Models;

namespace HotelApp.Views;

public partial class BookingsPage : Page
{
    private List<Booking> _all = [];

    public BookingsPage()
    {
        InitializeComponent();
        LoadData();
    }

    private void LoadData()
    {
        _all = MainWindow.Db.GetAllBookings();
        ApplyFilter();
        int active = _all.Count(b => b.Status == "Foglalt");
        int checkedIn = _all.Count(b => b.Status == "Becsekkolva");
        TxtStats.Text = $"{_all.Count} foglalás összesen · {active} foglalt · {checkedIn} bent tartózkodik";
    }

    private void ApplyFilter()
    {
        if (BookGrid == null) return;
        IEnumerable<Booking> filtered = _all;
        if (FilterActive?.IsChecked == true) filtered = filtered.Where(b => b.Status == "Foglalt");
        if (FilterCheckedIn?.IsChecked == true) filtered = filtered.Where(b => b.Status == "Becsekkolva");
        if (FilterCheckedOut?.IsChecked == true) filtered = filtered.Where(b => b.Status == "Kicsekkolva");
        BookGrid.ItemsSource = filtered.ToList();
    }

    private void Filter_Changed(object sender, RoutedEventArgs e) => ApplyFilter();

    private void BookGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var b = BookGrid.SelectedItem as Booking;
        BtnCheckIn.IsEnabled = b?.Status == "Foglalt";
        BtnCheckOut.IsEnabled = b?.Status == "Becsekkolva";
        BtnDelete.IsEnabled = b != null;
    }

    private void AddBooking_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new BookingDialog(new Booking()) { Owner = Window.GetWindow(this) };
        if (dlg.ShowDialog() == true) { MainWindow.Db.SaveBooking(dlg.Booking); LoadData(); }
    }

    private void CheckIn_Click(object sender, RoutedEventArgs e)
    {
        if (BookGrid.SelectedItem is not Booking b) return;
        b.Status = "Becsekkolva";
        MainWindow.Db.SaveBooking(b);
        LoadData();
        MessageBox.Show($"{b.Guest?.FullName} sikeresen becsekkolva a(z) {b.Room?.RoomNumber} szobába!",
            "Check-in sikeres", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void CheckOut_Click(object sender, RoutedEventArgs e)
    {
        if (BookGrid.SelectedItem is not Booking b) return;
        if (MessageBox.Show($"Biztosan kicsekkolja {b.Guest?.FullName} vendéget?\nSzoba visszakerül a szabad szobák közé.",
            "Check-out megerősítése", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        {
            b.Status = "Kicsekkolva";
            MainWindow.Db.SaveBooking(b);
            LoadData();
        }
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (BookGrid.SelectedItem is not Booking b) return;
        if (MessageBox.Show("Biztosan törli a foglalást?", "Törlés",
            MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
        {
            MainWindow.Db.DeleteBooking(b.Id, b.RoomId);
            LoadData();
        }
    }
}