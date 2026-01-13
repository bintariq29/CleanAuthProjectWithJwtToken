using CleanAuthProject.DTO;

namespace CleanAuthProject.Interfaces.IServices
{
    public interface IUserService
    {
        public  Task<GetUserDto> RegisterUser(CreateUserDto createUserDto);
        public Task<GetUserDto?> GetUserInfoById(int id);

        public Task<List<GetUserDto>?> GetAllUsersInfo();
        public Task<string?> GetTokenByLogin(LoginUserDto loginUserDto);

    }
}
