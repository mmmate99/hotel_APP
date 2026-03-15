using Microsoft.Data.Sqlite;
using HotelApp.Models;

namespace HotelApp.Data;

public class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService(string dbPath = "hotel.db")
    {
        _connectionString = $"Data Source={dbPath}";
        InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        conn.Execute(@"
            CREATE TABLE IF NOT EXISTS Rooms (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                RoomNumber TEXT NOT NULL UNIQUE,
                Type TEXT NOT NULL,
                Floor INTEGER NOT NULL,
                PricePerNight REAL NOT NULL,
                IsAvailable INTEGER NOT NULL DEFAULT 1,
                Description TEXT
            );

            CREATE TABLE IF NOT EXISTS Guests (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                FirstName TEXT NOT NULL,
                LastName TEXT NOT NULL,
                Email TEXT,
                Phone TEXT,
                IdNumber TEXT,
                Address TEXT
            );

            CREATE TABLE IF NOT EXISTS Bookings (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                RoomId INTEGER NOT NULL,
                GuestId INTEGER NOT NULL,
                CheckIn TEXT NOT NULL,
                CheckOut TEXT NOT NULL,
                Status TEXT NOT NULL DEFAULT 'Foglalt',
                TotalPrice REAL NOT NULL,
                Notes TEXT,
                FOREIGN KEY(RoomId) REFERENCES Rooms(Id),
                FOREIGN KEY(GuestId) REFERENCES Guests(Id)
            );
        ");

        // Seed demo data if empty
        var count = (long)(conn.ExecuteScalar("SELECT COUNT(*) FROM Rooms") ?? 0L);
        if (count == 0)
            SeedData(conn);
    }

    private static void SeedData(SqliteConnection conn)
    {
        string[] types = ["Egyágyas", "Kétágyas", "Suite"];
        decimal[] prices = [12000, 18000, 35000];
        int n = 1;
        for (int floor = 1; floor <= 3; floor++)
        {
            for (int r = 1; r <= 4; r++, n++)
            {
                int ti = (n - 1) % 3;
                conn.Execute($@"
                    INSERT INTO Rooms (RoomNumber, Type, Floor, PricePerNight, IsAvailable, Description)
                    VALUES ('{floor}{r:D2}', '{types[ti]}', {floor}, {prices[ti]}, 1, '{types[ti]} szoba a {floor}. emeleten');
                ");
            }
        }
    }

    // ── ROOMS ──────────────────────────────────────────────────────────────

    public List<Room> GetAllRooms()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Rooms ORDER BY Floor, RoomNumber";
        return ReadRooms(cmd);
    }

    public void SaveRoom(Room room)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        if (room.Id == 0)
            conn.Execute($@"INSERT INTO Rooms (RoomNumber,Type,Floor,PricePerNight,IsAvailable,Description)
                            VALUES ('{room.RoomNumber}','{room.Type}',{room.Floor},{room.PricePerNight.ToString(System.Globalization.CultureInfo.InvariantCulture)},{(room.IsAvailable?1:0)},'{room.Description}')");
        else
            conn.Execute($@"UPDATE Rooms SET RoomNumber='{room.RoomNumber}',Type='{room.Type}',Floor={room.Floor},
                            PricePerNight={room.PricePerNight.ToString(System.Globalization.CultureInfo.InvariantCulture)},IsAvailable={(room.IsAvailable?1:0)},Description='{room.Description}' WHERE Id={room.Id}");
    }

    public void DeleteRoom(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        conn.Execute($"DELETE FROM Rooms WHERE Id={id}");
    }

    // ── GUESTS ─────────────────────────────────────────────────────────────

    public List<Guest> GetAllGuests()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Guests ORDER BY LastName, FirstName";
        return ReadGuests(cmd);
    }

    public void SaveGuest(Guest guest)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        if (guest.Id == 0)
            conn.Execute($@"INSERT INTO Guests (FirstName,LastName,Email,Phone,IdNumber,Address)
                            VALUES ('{Esc(guest.FirstName)}','{Esc(guest.LastName)}','{Esc(guest.Email)}','{Esc(guest.Phone)}','{Esc(guest.IdNumber)}','{Esc(guest.Address)}')");
        else
            conn.Execute($@"UPDATE Guests SET FirstName='{Esc(guest.FirstName)}',LastName='{Esc(guest.LastName)}',
                            Email='{Esc(guest.Email)}',Phone='{Esc(guest.Phone)}',IdNumber='{Esc(guest.IdNumber)}',Address='{Esc(guest.Address)}' WHERE Id={guest.Id}");
    }

    public void DeleteGuest(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        conn.Execute($"DELETE FROM Guests WHERE Id={id}");
    }

    // ── BOOKINGS ───────────────────────────────────────────────────────────

    public List<Booking> GetAllBookings()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT b.*, r.RoomNumber,r.Type,r.Floor,r.PricePerNight,r.IsAvailable,r.Description,
                   g.FirstName,g.LastName,g.Email,g.Phone,g.IdNumber,g.Address
            FROM Bookings b
            JOIN Rooms r ON b.RoomId=r.Id
            JOIN Guests g ON b.GuestId=g.Id
            ORDER BY b.CheckIn DESC";
        var list = new List<Booking>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            var b = new Booking
            {
                Id = reader.GetInt32(0),
                RoomId = reader.GetInt32(1),
                GuestId = reader.GetInt32(2),
                CheckIn = DateTime.Parse(reader.GetString(3)),
                CheckOut = DateTime.Parse(reader.GetString(4)),
                Status = reader.GetString(5),
                TotalPrice = (decimal)reader.GetDouble(6),
                Notes = reader.IsDBNull(7) ? "" : reader.GetString(7),
                Room = new Room { Id = reader.GetInt32(1), RoomNumber = reader.GetString(8), Type = reader.GetString(9), Floor = reader.GetInt32(10), PricePerNight = (decimal)reader.GetDouble(11), IsAvailable = reader.GetInt32(12) == 1, Description = reader.IsDBNull(13) ? "" : reader.GetString(13) },
                Guest = new Guest { Id = reader.GetInt32(2), FirstName = reader.GetString(14), LastName = reader.GetString(15), Email = reader.IsDBNull(16)?"":reader.GetString(16), Phone = reader.IsDBNull(17)?"":reader.GetString(17), IdNumber = reader.IsDBNull(18)?"":reader.GetString(18), Address = reader.IsDBNull(19)?"":reader.GetString(19) }
            };
            list.Add(b);
        }
        return list;
    }

    public void SaveBooking(Booking booking)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        if (booking.Id == 0)
        {
            conn.Execute($@"INSERT INTO Bookings (RoomId,GuestId,CheckIn,CheckOut,Status,TotalPrice,Notes)
                            VALUES ({booking.RoomId},{booking.GuestId},'{booking.CheckIn:yyyy-MM-dd}','{booking.CheckOut:yyyy-MM-dd}','{booking.Status}',{booking.TotalPrice.ToString(System.Globalization.CultureInfo.InvariantCulture)},'{Esc(booking.Notes)}')");
            conn.Execute($"UPDATE Rooms SET IsAvailable=0 WHERE Id={booking.RoomId}");
        }
        else
        {
            conn.Execute($@"UPDATE Bookings SET RoomId={booking.RoomId},GuestId={booking.GuestId},CheckIn='{booking.CheckIn:yyyy-MM-dd}',
                            CheckOut='{booking.CheckOut:yyyy-MM-dd}',Status='{booking.Status}',TotalPrice={booking.TotalPrice.ToString(System.Globalization.CultureInfo.InvariantCulture)},Notes='{Esc(booking.Notes)}' WHERE Id={booking.Id}");
            if (booking.Status == "Kicsekkolva")
                conn.Execute($"UPDATE Rooms SET IsAvailable=1 WHERE Id={booking.RoomId}");
        }
    }

    public void DeleteBooking(int id, int roomId)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        conn.Execute($"DELETE FROM Bookings WHERE Id={id}");
        conn.Execute($"UPDATE Rooms SET IsAvailable=1 WHERE Id={roomId}");
    }

    // ── HELPERS ────────────────────────────────────────────────────────────

    private static string Esc(string? s) => (s ?? "").Replace("'", "''");

    private static List<Room> ReadRooms(SqliteCommand cmd)
    {
        var list = new List<Room>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new Room { Id = r.GetInt32(0), RoomNumber = r.GetString(1), Type = r.GetString(2), Floor = r.GetInt32(3), PricePerNight = (decimal)r.GetDouble(4), IsAvailable = r.GetInt32(5) == 1, Description = r.IsDBNull(6) ? "" : r.GetString(6) });
        return list;
    }

    private static List<Guest> ReadGuests(SqliteCommand cmd)
    {
        var list = new List<Guest>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new Guest { Id = r.GetInt32(0), FirstName = r.GetString(1), LastName = r.GetString(2), Email = r.IsDBNull(3)?"":r.GetString(3), Phone = r.IsDBNull(4)?"":r.GetString(4), IdNumber = r.IsDBNull(5)?"":r.GetString(5), Address = r.IsDBNull(6)?"":r.GetString(6) });
        return list;
    }
}

// Mini extension to reduce boilerplate
file static class ConnExt
{
    public static void Execute(this SqliteConnection conn, string sql)
    {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.ExecuteNonQuery();
    }
    public static object? ExecuteScalar(this SqliteConnection conn, string sql)
    {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        return cmd.ExecuteScalar();
    }
}
