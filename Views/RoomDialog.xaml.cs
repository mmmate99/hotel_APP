using System.Windows;
using HotelApp.Models;

namespace HotelApp.Views;

public partial class RoomDialog : Window
{
    public Room Room { get; private set; }

    public RoomDialog(Room room)
    {
        InitializeComponent();
        Room = room;
        TxtNumber.Text = room.RoomNumber;
        TxtFloor.Text = room.Floor == 0 ? "" : room.Floor.ToString();
        TxtPrice.Text = room.PricePerNight == 0 ? "" : room.PricePerNight.ToString();
        TxtDesc.Text = room.Description;
        ChkAvailable.IsChecked = room.Id == 0 || room.IsAvailable;

        // Set combobox
        foreach (System.Windows.Controls.ComboBoxItem item in CmbType.Items)
            if (item.Content.ToString() == room.Type) { CmbType.SelectedItem = item; break; }
        if (CmbType.SelectedIndex < 0) CmbType.SelectedIndex = 0;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtNumber.Text)) { Msg("Add meg a szobaszámot!"); return; }
        if (!int.TryParse(TxtFloor.Text, out int floor)) { Msg("Érvényes emeletszámot adj meg!"); return; }
        if (!decimal.TryParse(TxtPrice.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal price))
        { Msg("Érvényes árat adj meg!"); return; }

        Room.RoomNumber = TxtNumber.Text.Trim();
        Room.Type = (CmbType.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString() ?? "Egyágyas";
        Room.Floor = floor;
        Room.PricePerNight = price;
        Room.Description = TxtDesc.Text.Trim();
        Room.IsAvailable = ChkAvailable.IsChecked == true;
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    private void Msg(string m) => MessageBox.Show(m, "Hiányzó adat", MessageBoxButton.OK, MessageBoxImage.Warning);
}
