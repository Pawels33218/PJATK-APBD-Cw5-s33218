using WebApplication1.Models;

namespace WebApplication1.AppData;


public class Data
{
     public static List<Room> Rooms { get; set; } = new List<Room>
    {
        new Room
        {
            Id = 1,
            Name = "sala 101",
            BuildingCode = "C",
            Floor = 1,
            Capacity = 20,
            HasProjector = true,
            IsActive = true
        },
        new Room
        {
            Id = 2,
            Name = "Lab 204",
            BuildingCode = "B",
            Floor = 2,
            Capacity = 14,
            HasProjector = true,
            IsActive = true
        },
        new Room
        {
            Id = 3,
            Name = "Pracownia 301",
            BuildingCode = "C",
            Floor = 3,
            Capacity = 15,
            HasProjector = false,
            IsActive = true
        },
        new Room
        {
            Id = 4,
            Name = "sala 002",
            BuildingCode = "A",
            Floor = 0,
            Capacity = 80,
            HasProjector = true,
            IsActive = true
        },
        new Room
        {
            Id = 5,
            Name = "lab 010",
            BuildingCode = "B",
            Floor = 0,
            Capacity = 22,
            HasProjector = false,
            IsActive = false
        }
    };

    public static List<Reservation> Reservations { get; set; } = new List<Reservation>
    {
        new Reservation
        {
            Id = 1,
            RoomId = 1,
            OrganizerName = "Maria Tama",
            Topic = "Podstawy zarzadzania",
            Date = new DateOnly(2026, 10, 10),
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(11, 30),
            Status = "confirmed"
        },
        new Reservation
        {
            Id = 2,
            RoomId = 2,
            OrganizerName = "Jan Patyk",
            Topic = "Podstawy programowania",
            Date = new DateOnly(2026, 5, 10),
            StartTime = new TimeOnly(10, 0),
            EndTime = new TimeOnly(22, 30),
            Status = "planned"
        },
        new Reservation
        {
            Id = 3,
            RoomId = 4,
            OrganizerName = "Tomasz Problem",
            Topic = "Konsultacje",
            Date = new DateOnly(2026, 9, 21),
            StartTime = new TimeOnly(8, 30),
            EndTime = new TimeOnly(11, 30),
            Status = "confirmed"
        },
        new Reservation
        {
            Id = 4,
            RoomId = 3,
            OrganizerName = "Darek Mops",
            Topic = "Chmura obliczeniowa",
            Date = new DateOnly(2026, 5, 22),
            StartTime = new TimeOnly(13, 0),
            EndTime = new TimeOnly(19, 0),
            Status = "cancelled"
        },
        new Reservation
        {
            Id = 5,
            RoomId = 1,
            OrganizerName = "Katarzyna Boczek",
            Topic = "API Testing",
            Date = new DateOnly(2026, 7, 10),
            StartTime = new TimeOnly(10, 0),
            EndTime = new TimeOnly(12, 0),
            Status = "confirmed"
        }
    };
}