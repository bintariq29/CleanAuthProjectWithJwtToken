using Microsoft.Identity.Client;

namespace CleanAuthProject.Entities
{
    public class User
    {
        public int userId { get; set; }
        public String Username { get; set; }
        public String PasswordHash { get; set; }

        public string Email { get; set; }
        public string designation { get; set; }
        

    }
}
