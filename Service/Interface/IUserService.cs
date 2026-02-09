using MYWebApplication.Model;

namespace MYWebApplication.Service.Interface
{
    public interface IUserService
    {
        void CreateUser(Users user);
        List<Users> GetAllUsers();
        void RegisterUser(Users user, string password);
        Users Authenticate(string email, string password);
        Users GetUserProfile(int userId);
        void UpdateUserProfile(Users user);
        void ChangePassword(int userId, string oldPassword, string newPassword);
        void DeleteUserAccount(int userId);
        Users GetUserByEmail(string email);    
        
    }

}
