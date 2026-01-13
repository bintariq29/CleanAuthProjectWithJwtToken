using AutoMapper;
using CleanAuthProject.DTO;
using CleanAuthProject.Entities;
using CleanAuthProject.Interfaces.IRepositories;
using CleanAuthProject.Interfaces.IServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CleanAuthProject.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository userRepository;
        private readonly IMapper mapper;
        private readonly IConfiguration configuration;

        public UserService(IUserRepository userRepository , IMapper mapper, IConfiguration configuration)
        {
            this.userRepository = userRepository;
            this.mapper = mapper;
            this.configuration = configuration;
        }

        string CreateToken(GetUserDto user)
        {
            var claims = new List<Claim> {

            new Claim(ClaimTypes.Name, user.Username)
            };
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration.GetValue<string>("AppSettings:Token")!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);
            var tokenDescriptor = new JwtSecurityToken(
                issuer: configuration.GetValue<string>("AppSettings:Issuer"),
                audience: configuration.GetValue<string>("AppSettings:Audience"),
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: creds
                );
            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }

        

        Task<List<GetUserDto>?> IUserService.GetAllUsersInfo()
        {
            throw new NotImplementedException();
        }

        async Task<string?> IUserService.GetTokenByLogin(LoginUserDto loginUserDto)
        {
            User? user = await userRepository.GetUserByUsername(loginUserDto.Username);
            if (user == null)
                return null;
            var verificationResult = new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, loginUserDto.Password);
            if (verificationResult == PasswordVerificationResult.Failed)
                return null;
            GetUserDto userDto= mapper.Map<GetUserDto>(user);
            string token = CreateToken(userDto);
            return token;

        }


        

        Task<GetUserDto?> IUserService.GetUserInfoById(int id)
        {
            throw new NotImplementedException();
        }

        async Task<GetUserDto?> IUserService.RegisterUser(CreateUserDto createUserDto)
        {
            CreateUserDto userDto = new();

            userDto.Username = createUserDto.Username;
            userDto.Password = new PasswordHasher<CreateUserDto>().HashPassword(userDto, createUserDto.Password);
           userDto.Email = createUserDto.Email;
            userDto.designation = createUserDto.designation;
            userDto.userId= createUserDto.userId;

            User? user= await userRepository.AddUser(mapper.Map<User>(userDto));
              if (user != null)
              {
                return mapper.Map<GetUserDto>(user);
            }
              return null;
        }
    }
}
