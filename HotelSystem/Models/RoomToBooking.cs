namespace HotelSystem.Models;

public class RoomToBooking
{
    public int Id{get; set;}
    public DateTime PlannedCheckInDate{get; set;}
    public DateTime PlannedCheckOutDate{get; set;}
    public DateTime? ActualCheckInDate{get; set;}
    public DateTime? ActualCheckOutDate{get; set;}

    public int RoomId{get; set;}
    public int BookingId{get; set;}
}