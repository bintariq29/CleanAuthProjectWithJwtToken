using CleanAuthProject.DTO;
using CleanAuthProject.Entities;
using CleanAuthProject.Interfaces.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CleanAuthProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private static User user = new();
        private readonly IConfiguration configuration;
        private readonly IUserService userService;

        public UserController(IConfiguration configuration , IUserService userService )
        {
            this.configuration = configuration;
            this.userService = userService;
        }
        [HttpPost("register")]
        public async Task<ActionResult<GetUserDto>>Register(CreateUserDto createUserDto)
        {
            var result =await userService.RegisterUser(createUserDto);
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<ActionResult<string?>> Login(LoginUserDto loginUserDto)
        {
            var result = await userService.GetTokenByLogin(loginUserDto);
            if (result == null)
            {
                return BadRequest("Invalid Credentials");
            }
            return Ok(result);
        }




    }
}
