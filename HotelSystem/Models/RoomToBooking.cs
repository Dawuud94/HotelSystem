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
    public int RoomNumber{get; set;}

    public bool IsCheckedIn
    {
        get
        {
            return ActualCheckInDate != null && ActualCheckOutDate==null;

        }
    
    }
    public bool IsCheckedOut
    {
        get
        {
            return ActualCheckOutDate != null;
        }
    }

}