using HotelSystem.Models;
namespace HotelSystem.Repositories.Interfaces; 

public interface IGuestRepository
{
    List<Guest>GetAll();
    Guest?GetById(int Id);
    void Add(Guest guest);
}