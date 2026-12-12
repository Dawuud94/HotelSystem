using MySqlConnector;
using HotelSystem.Data;
using HotelSystem.Models;
namespace HotelSystem.Repositories;

public class GuestRepository
{
    private readonly DatabaseConnection _database;
    public GuestRepository(DatabaseConnection database)
    {
        _database = database;
    }
    public List<Guest> GetAllGuests()
    {
        List<Guest> guests= new List<Guest>();
        using var connection = _database.GetConnection();
        connection.Open();

        string sql="SELECT ID, NAME FROM GUEST";

        using var command= new MySqlCommand(sql, connection);
        using var reader= command.ExecuteReader();

        while (reader.Read())
        {
            Guest guest= new Guest
            {
                Id = reader.GetInt32("ID"),
                Name = reader.GetString("Name")
            };
            guests.Add(guest);
        }
        return guests;
    }

}
