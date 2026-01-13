using CleanAuthProject.Data;
using CleanAuthProject.Entities;
using CleanAuthProject.Interfaces.IRepositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CleanAuthProject.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly MyDbContext dbContext;

        public UserRepository(MyDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
       async Task<User?> IUserRepository.AddUser(User user)
        {
            await dbContext.Users.AddAsync(user);
            var result = await dbContext.SaveChangesAsync();
            await dbContext.SaveChangesAsync();
            var registeredUser=await dbContext.Users.FirstOrDefaultAsync(u=>u.Username==user.Username);
            return registeredUser;
        }

        async Task<List<User>?> IUserRepository.GetAllUsers()
        {
            var users = await dbContext.Users.ToListAsync();
            return users.Count > 0 ? users : null;
        }

       async Task<bool?> IUserRepository.GetTokenByLogin(string username, string PasswordHash)
        {
            var user = await dbContext.Users
      .FirstOrDefaultAsync(u => u.Username == username && u.PasswordHash == PasswordHash);

            if (user != null)
                return true;
            return null; 

        }

       async Task<User?> IUserRepository.GetUserById(int id)
        {
            var user =await dbContext.Users.FindAsync(id);
            if (user == null)
            {
                return null;
            }
            return user;
        }

        async Task<User?> IUserRepository.GetUserByUsername(string username)
        {
            return await dbContext.Users.FirstOrDefaultAsync(u => u.Username == username);

        }
    }
}
