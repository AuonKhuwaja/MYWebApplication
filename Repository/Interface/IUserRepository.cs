using MYWebApplication.Model;

namespace MYWebApplication.Repository.Interface
{
    public interface IUserRepository
    {
        void AddUser(Users user);
        Users GetUserById(int userId);
        Users GetUserByEmail(string email);
        IEnumerable<Users> GetAllUsers();
        void UpdateUser(Users user);
        string DeleteUser(int userId);
        bool EmailExists(string email);
      
    }

}
