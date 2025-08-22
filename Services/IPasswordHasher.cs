namespace TakealotAdminPortal.Services
{
    public interface IPasswordHasher
    {
        string Hash(string input);
    }
}
