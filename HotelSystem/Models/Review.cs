namespace HotelSystem.Models;

public class Review
{
    public int Id{get;set;}
    private string _comment;
    private int _grade;
    public string Comment{
        get{return _comment;}
        set{if(string.IsNullOrWhiteSpace(value))
        throw new HotelException("Kommentaren får inte vara tomt");
        if(value.Trim().Length> 200)
        throw new HotelException("Komentaren får inte vara mew än 200 ord");}
    }
    public int Grade
    {
        get{return _grade;}
        set{if(value< 1|| value > 5)
        throw new HotelException("Betyget måste vara mellan 1 till 5");
        _grade= value;
        }
    }
    public int BookingId{get;set;}
    public string BookingCode{get;set;} ="";
}