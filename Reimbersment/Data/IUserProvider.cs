namespace Reimbersment.Data
{
    public interface IUserProvider
    {
        string GetCurrentUser();
        void SetCurrentUser(string email);
    }
}
