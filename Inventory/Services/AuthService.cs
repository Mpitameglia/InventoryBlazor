namespace Inventory.Services
{
    public class AuthService
    {
        private bool _isAuthenticated = false;

        private const string USERNAME = "admin";
        private const string PASSWORD = "1234";

        // <-- Asegúrate de que el método sea public
        public bool Login(string username, string password)
        {
            if (username == USERNAME && password == PASSWORD)
            {
                _isAuthenticated = true;
                return true;
            }

            return false;
        }

        public void Logout()
        {
            _isAuthenticated = false;
        }

        public bool IsAuthenticated() => _isAuthenticated;
    }
}
