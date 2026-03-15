using System.Windows;
using HotelApp.Models;

namespace HotelApp.Views;

public partial class GuestDialog : Window
{
    public Guest Guest { get; private set; }

    public GuestDialog(Guest guest)
    {
        InitializeComponent();
        Guest = guest;
        TxtLast.Text = guest.LastName;
        TxtFirst.Text = guest.FirstName;
        TxtEmail.Text = guest.Email;
        TxtPhone.Text = guest.Phone;
        TxtId.Text = guest.IdNumber;
        TxtAddress.Text = guest.Address;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtLast.Text) || string.IsNullOrWhiteSpace(TxtFirst.Text))
        { MessageBox.Show("A vendég neve kötelező!", "Hiányzó adat", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

        Guest.LastName = TxtLast.Text.Trim();
        Guest.FirstName = TxtFirst.Text.Trim();
        Guest.Email = TxtEmail.Text.Trim();
        Guest.Phone = TxtPhone.Text.Trim();
        Guest.IdNumber = TxtId.Text.Trim();
        Guest.Address = TxtAddress.Text.Trim();
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
