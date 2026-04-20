using apbd_tutorial5_s32909.Models;

namespace apbd_tutorial5_s32909.Repositories;

public static class RoomsRepository
{
    public static List<Room> Rooms { get; set; } = new List<Room>()
    {
        new Room { Id = 1, Name = "Room 1", BuildingCode = "100", Floor = 1, Capacity = 4, HasProjector = true, IsActive =  true },
        new Room { Id = 2, Name = "Room 2", BuildingCode = "101", Floor = 2, Capacity = 1, HasProjector = true, IsActive =  true },
        new Room { Id = 3, Name = "Room 3", BuildingCode = "101", Floor = 3, Capacity = 2, HasProjector = false, IsActive =  true },
        new Room { Id = 4, Name = "Room 4", BuildingCode = "102", Floor = 5, Capacity = 2, HasProjector = true, IsActive =  false },
        new Room { Id = 5, Name = "Room 5", BuildingCode = "103", Floor = 6, Capacity = 3, HasProjector = true, IsActive =  true },
    };

    public static List<Reservation> Reservations { get; set; } = new List<Reservation>()
    {
        new Reservation { Id = 1, RoomId = 1, OrganizerName = "John Doe", Topic = "C# Basics", 
            Date = new DateOnly(2026, 5, 10), 
            StartTime = new TimeOnly(9, 0, 0), EndTime = new TimeOnly(11, 0, 0), 
            Status = "confirmed" },
        
        new Reservation { Id = 2, RoomId = 1, OrganizerName = "Jane Smith", Topic = "Advanced C#", 
            Date = new DateOnly(2026, 5, 10), 
            StartTime = new TimeOnly(12, 0, 0), EndTime = new TimeOnly(14, 0, 0), 
            Status = "planned" },
        
        new Reservation { Id = 3, RoomId = 3, OrganizerName = "Alice Brown", Topic = "Architecture", 
            Date = new DateOnly(2026, 5, 11), 
            StartTime = new TimeOnly(10, 0, 0), EndTime = new TimeOnly(15, 0, 0), 
            Status = "confirmed" },
        
        new Reservation { Id = 4, RoomId = 5, OrganizerName = "Bob White", Topic = "Web API", 
            Date = new DateOnly(2026, 5, 12), 
            StartTime = new TimeOnly(8, 0, 0), EndTime = new TimeOnly(10, 0, 0), 
            Status = "cancelled" },
        
        new Reservation { Id = 5, RoomId = 2, OrganizerName = "Charlie Green", Topic = "Testing", 
            Date = new DateOnly(2026, 5, 13), 
            StartTime = new TimeOnly(13, 0, 0), EndTime = new TimeOnly(16, 0, 0), 
            Status = "confirmed" }
    };
}