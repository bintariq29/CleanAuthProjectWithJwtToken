using CleanAuthProject.Entities;

namespace CleanAuthProject.Interfaces.IRepositories
{
    public interface IUserRepository
    {
        Task<User?> AddUser(User user);
       Task<User?> GetUserById(int id);
         Task<List<User>?> GetAllUsers();
        Task<bool?> GetTokenByLogin(string username, string PasswordHash);
        Task<User?> GetUserByUsername(string username);
    }
}
