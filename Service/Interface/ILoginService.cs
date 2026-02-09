namespace MYWebApplication.Service.Interface
{
    public interface ILoginService
    {
        string Login(string email, string password);
        void Logout(string userId);
        void RegisterAccount(string email, string password);
        void ForgotPassword(string email);
        void ResetPassword(string token, string newPassword);
        void UpdatePassword(string userId, string oldPassword, string newPassword); 
    }
}
