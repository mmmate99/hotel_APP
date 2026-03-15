using System.Windows;
using System.Windows.Controls;
using HotelApp.Data;

namespace HotelApp.Views;

public partial class MainWindow : Window
{
    public static DatabaseService Db { get; } = new DatabaseService();

    public MainWindow()
    {
        InitializeComponent();
        Loaded += (s, e) => MainFrame.Navigate(new RoomsPage());
    }

    private void Nav_Checked(object sender, RoutedEventArgs e)
    {
        if (MainFrame == null) return;
        if (sender == NavRooms) MainFrame.Navigate(new RoomsPage());
        if (sender == NavGuests) MainFrame.Navigate(new GuestsPage());
        if (sender == NavBookings) MainFrame.Navigate(new BookingsPage());
    }
}