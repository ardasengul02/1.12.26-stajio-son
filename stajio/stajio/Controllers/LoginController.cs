namespace stajio.Controllers
{
    public class LoginController
    {
        public (int UserId, string UserType, string Username)? Login(string email, string password)
        {
            return DemoUserStore.Login(email, password);
        }
    }
}
