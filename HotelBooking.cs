using System.Collections.Generic;
 
namespace BookingSystem;
 
public class HotelBooking
{
    private int _currentRoomNumber = 0;
    private static List<Guest> Guests = new List<Guest>(); 
    private IDatabase _database = null!; 
    private IRoomService _roomService = null!;
    private string _hotelName;
    private static object _lock = new object();
 
    public HotelBooking(string name, IDatabase db, IRoomService roomService)
    {
        _hotelName = name;
        _database = db;
        _roomService = roomService;
    }
 
    public void RegisterGuest(Guest g)
    {
        _currentRoomNumber++;
        Guests.Add(g);
        g.RoomNumber = _currentRoomNumber;
    }
 
    public async void CheckAvailability(int roomId)
    {
        lock (_lock)
        {
            var available = _roomService.IsAvailable(roomId).Result; 
            if (!available)
                throw new Exception("Room is not available!");
        }
    }
 
    public async void SaveBooking()
    {
        var data = new
        {
            Hotel = _hotelName,
            Guests = Guests.Select(g => new { g.Name, g.RoomNumber }).ToList()
        };
 
        await _database.SaveAsync(data); 
    }
 
    public static string GetAllGuestNames()
    {
        string result = "";
        foreach (var g in Guests)
            result += g.Name; 
 
        return  result;
    }
}
 
public class Guest
{
    public string Name { get; set; }
    public int RoomNumber { get; set; }
}
 
public interface IDatabase
{
    Task SaveAsync(object data);
}
 
public interface IRoomService
{
    Task<bool> IsAvailable(int roomId);
}