using MYWebApplication.Model;
using MYWebApplication.Repository.Interface;
using MYWebApplication.Service.Interface;

namespace MYWebApplication.Service.Implementation
{
    public class UserService : IUserService
    {
        private  IUserRepository _userRepository;
        public UserService( IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }   
        public Users Authenticate(string email, string password)
        {
            throw new NotImplementedException();
        }
        public Users GetUserByEmail(string email)
        {
            var user = _userRepository.GetUserByEmail(email);
            if (user != null)
            {
                return user;
            }
            else
            {
               return null; 
            }
        }   
        public void ChangePassword(int userId, string oldPassword, string newPassword)
        {
            throw new NotImplementedException();
        }
        public void DeleteUserAccount(int userId)
        {
            _userRepository.DeleteUser(userId);
        }
        public Users GetUserProfile(int userId)
        {
            var user = _userRepository.GetUserById(userId);
            if (user != null)
            {
                return user;
            }
            else
            {
                return null;
            }
        }

        public void RegisterUser(Users user, string password)
        {
            throw new NotImplementedException();
        }

        public void UpdateUserProfile(Users user)
        {
            _userRepository.UpdateUser(user);
        }
        public void CreateUser(Users user)
        {

            _userRepository.AddUser(user);
        }

        public List<Users> GetAllUsers()
        {
            var list = _userRepository.GetAllUsers();
            return list?.ToList() ?? new List<Users>();
        }
    }
}
