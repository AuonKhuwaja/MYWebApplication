using System.ComponentModel.DataAnnotations;

namespace MYWebApplication.Model
{
    public class Users
    {
        [Key]
        public int UserID { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; } = "";
        public string PasswordHash { get; set; }="";
        public string PhoneNumber { get; set; } = "";   
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool? flgActive { get; set; }

        public bool? flgDelete { get; set; }
    }

}
