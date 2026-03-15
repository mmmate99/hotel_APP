namespace HotelApp.Models;

public class Room
{
    public int Id { get; set; }
    public string RoomNumber { get; set; } = "";
    public string Type { get; set; } = "";       // Egyágyas, Kétágyas, Suite
    public int Floor { get; set; }
    public decimal PricePerNight { get; set; }
    public bool IsAvailable { get; set; } = true;
    public string Description { get; set; } = "";

    public string StatusText => IsAvailable ? "Szabad" : "Foglalt";
    public string DisplayName => $"{RoomNumber} – {Type} ({Floor}. emelet)";
}

public class Guest
{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string IdNumber { get; set; } = "";   // személyi igazolvány / útlevél
    public string Address { get; set; } = "";

    public string FullName => $"{LastName} {FirstName}";
}

public class Booking
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public int GuestId { get; set; }
    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }
    public string Status { get; set; } = "Foglalt"; // Foglalt, Becsekkolva, Kicsekkolva
    public decimal TotalPrice { get; set; }
    public string Notes { get; set; } = "";

    // Navigation
    public Room? Room { get; set; }
    public Guest? Guest { get; set; }

    public int Nights => Math.Max(1, (CheckOut - CheckIn).Days);
    public string PeriodText => $"{CheckIn:yyyy.MM.dd} – {CheckOut:yyyy.MM.dd} ({Nights} éj)";
}
