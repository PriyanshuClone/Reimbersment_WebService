namespace Reimbersment.Data
{
    public class UserProvider : IUserProvider
    {
        private static readonly AsyncLocal<string> _currentUser = new();

        public string GetCurrentUser()
        {
            return _currentUser.Value ?? "anonymous@user.com"; // Default 
        }

        public void SetCurrentUser(string email)
        {
            _currentUser.Value = email;
        }
    }
}
