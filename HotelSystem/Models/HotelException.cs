namespace HotelSystem.Models;

public class HotelException: Exception
{
    public HotelException(string massage): base(massage){}
}