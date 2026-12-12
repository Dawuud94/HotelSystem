using MySqlConnector;
using HotelSystem.Data;
using HotelSystem.Models;
using HotelSystem.Repositories.Interfaces;
namespace HotelSystem.Repositories;

public class StaffRepository : IStaffRepository
{
    private readonly DatabaseConnection _database;
    public StaffRepository(DatabaseConnection database)
    {
        _database= database;
    }
    //Hämta all personal
    public List<Staff> GetAll()
    {
        List<Staff>staffList= new List<Staff>();
        using var connection= _database.GetConnection();
        connection.Open();
        string sql = "SELECT ID, Name FROM Staff";
                
        //kör sql-frågan
        using var command= new MySqlCommand(sql, connection);
        using var reader= command.ExecuteReader();

        while (reader.Read())
        {
            Staff staff= new Staff
            {
                Id= reader.GetInt32("ID"),
                Name= reader.GetString("Name")
            };
            staffList.Add(staff);
        } 
        return staffList;
    }
    public Staff? GetById(int id)
    {
        using var connection = _database.GetConnection();
        connection.Open();
        string sql= "SELECT ID, Name FROM Staff WHERE ID = @id";
        //kör sql-frågan
        using var command = new MySqlCommand(sql, connection);
        //skickar in ID som vi vill söka efter
        command.Parameters.AddWithValue("@id", id);

        //läser resultatet från databasen
        using var reader= command.ExecuteReader();

        if (reader.Read())
        {
            return new Staff
            {
                Id= reader.GetInt32("ID"),
                Name= reader.GetString("Name")
            };
        }
        return null;
    }   
}