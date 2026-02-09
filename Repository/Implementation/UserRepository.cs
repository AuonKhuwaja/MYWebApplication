using Microsoft.EntityFrameworkCore;
using MYWebApplication.DBConnection;
using MYWebApplication.Model;

namespace MYWebApplication.Repository.Interface
{
    public class UserRepository:IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }
        public void AddUser(Users user)
        {
            _context.Add(user);
            _context.SaveChanges();
        }
        public string DeleteUser(int userId)
        {
            var userexist= _context.Users.Where(x => x.UserID == userId).FirstOrDefault();
            if (userexist == null)
            {
                return "User not exist";
            }
            else
            {
                userexist.flgDelete = true;
                _context.Users.Update(userexist);
                _context.SaveChanges();
                return "Deleted Sucessfully";
            }
        }
        public bool EmailExists(string email)
        {
            var emailexist = _context.Users.Where(x => x.Email == email).FirstOrDefault();
            if (emailexist!=null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public IEnumerable<Users> GetAllUsers()
        {
            return _context.Users.ToList();
        }
        public Users? GetUserByEmail(string email)
        {
            return _context.Users.FirstOrDefault(x => x.Email == email);
        }
        public Users? GetUserById(int userId)
        {
              return _context.Users.Where(x => x.UserID == userId).FirstOrDefault();
        }
        public void UpdateUser(Users user)
        {
            _context.Users.Update(user);
            _context.SaveChanges();
        }
    }
}
