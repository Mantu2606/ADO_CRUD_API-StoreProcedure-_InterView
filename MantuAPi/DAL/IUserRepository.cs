using MantuAPi.Model;

namespace MantuAPi.DAL
{
    public interface IUserRepository
    {
        string Insert(User user);
        string Update(User user);
        string delete(int userId);
        List<UserDto> GetAll();
        UserDto GetById(int userId);
        List<Habbits> GetAllHabbits();
        List<Location> GetAllLocations();
    }
}
