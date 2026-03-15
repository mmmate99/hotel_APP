using System.Windows;
using System.Windows.Controls;
using HotelApp.Models;

namespace HotelApp.Views;

public partial class BookingDialog : Window
{
    public Booking Booking { get; private set; }
    private List<Room> _rooms = [];

    public BookingDialog(Booking booking)
    {
        InitializeComponent();
        Booking = booking;

        // Load guests
        var guests = MainWindow.Db.GetAllGuests();
        CmbGuest.ItemsSource = guests;

        // Load only available rooms
        _rooms = MainWindow.Db.GetAllRooms().Where(r => r.IsAvailable).ToList();
        CmbRoom.ItemsSource = _rooms;

        // Default dates
        DpCheckIn.SelectedDate = DateTime.Today;
        DpCheckOut.SelectedDate = DateTime.Today.AddDays(1);

        // Pre-select if editing
        if (booking.GuestId > 0)
            CmbGuest.SelectedItem = guests.FirstOrDefault(g => g.Id == booking.GuestId);
        if (booking.RoomId > 0)
            CmbRoom.SelectedItem = _rooms.FirstOrDefault(r => r.Id == booking.RoomId);
        if (booking.CheckIn != default) DpCheckIn.SelectedDate = booking.CheckIn;
        if (booking.CheckOut != default) DpCheckOut.SelectedDate = booking.CheckOut;

        TxtNotes.Text = booking.Notes;
        RecalcTotal();
    }

    private void CmbRoom_Changed(object sender, SelectionChangedEventArgs e) => RecalcTotal();
    private void Date_Changed(object sender, SelectionChangedEventArgs e) => RecalcTotal();

    private void RecalcTotal()
    {
        if (CmbRoom?.SelectedItem is not Room room) { TxtTotal.Text = "–"; return; }
        if (DpCheckIn?.SelectedDate == null || DpCheckOut?.SelectedDate == null) { TxtTotal.Text = "–"; return; }

        int nights = Math.Max(1, (DpCheckOut.SelectedDate.Value - DpCheckIn.SelectedDate.Value).Days);
        decimal total = nights * room.PricePerNight;
        TxtTotal.Text = $"{total:N0} Ft  ({nights} éj × {room.PricePerNight:N0} Ft)";
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (CmbGuest.SelectedItem is not Guest guest)
        { Msg("Válassz vendéget!"); return; }
        if (CmbRoom.SelectedItem is not Room room)
        { Msg("Válassz szobát!"); return; }
        if (DpCheckIn.SelectedDate == null || DpCheckOut.SelectedDate == null)
        { Msg("Add meg az érkezés és távozás dátumát!"); return; }
        if (DpCheckOut.SelectedDate <= DpCheckIn.SelectedDate)
        { Msg("A távozás dátuma az érkezés után kell legyen!"); return; }

        int nights = Math.Max(1, (DpCheckOut.SelectedDate.Value - DpCheckIn.SelectedDate.Value).Days);

        Booking.GuestId = guest.Id;
        Booking.Guest = guest;
        Booking.RoomId = room.Id;
        Booking.Room = room;
        Booking.CheckIn = DpCheckIn.SelectedDate.Value;
        Booking.CheckOut = DpCheckOut.SelectedDate.Value;
        Booking.TotalPrice = nights * room.PricePerNight;
        Booking.Status = "Foglalt";
        Booking.Notes = TxtNotes.Text.Trim();

        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    private void Msg(string m) => MessageBox.Show(m, "Hiányzó adat", MessageBoxButton.OK, MessageBoxImage.Warning);
}
