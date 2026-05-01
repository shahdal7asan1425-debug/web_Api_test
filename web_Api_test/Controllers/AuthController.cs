using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using web_Api_test.DTOs;

namespace web_Api_test.Controllers
{
    /// <summary>
    /// Handles user authentication operations such as registration and login.
    /// </summary>
    /// <remarks>
    /// This controller provides endpoints for creating a new user account
    /// and generating a JWT token for authenticated users.
    /// </remarks>
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IConfiguration _config;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthController"/> class.
        /// </summary>
        /// <param name="userManager">Provides APIs for managing users in the identity store.</param>
        /// <param name="config">Provides access to application configuration values such as JWT settings.</param>
        public AuthController(UserManager<IdentityUser> userManager, IConfiguration config)
        {
            _userManager = userManager;
            _config = config;
        }

        /// <summary>
        /// Registers a new user in the database.
        /// </summary>
        /// <param name="dto">
        /// The user registration data including username, email, and password.
        /// </param>
        /// <returns>
        /// Returns a success message if the user is created successfully,
        /// or an error response if validation fails or the user already exists.
        /// </returns>
        /// <response code="200">User created successfully in the database.</response>
        /// <response code="400">Invalid input data, user already exists, or user creation failed.</response>
        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userExist = await _userManager.FindByNameAsync(dto.UserName);

            if (userExist != null)
                return BadRequest("User already exists");

            var user = new IdentityUser
            {
                UserName = dto.UserName,
                Email = dto.Email
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok("Created Successfully");
        }

        /// <summary>
        /// Authenticates a user and returns a JWT token.
        /// </summary>
        /// <param name="dto">
        /// The login data including username and password.
        /// </param>
        /// <returns>
        /// Returns a JWT token if the username and password are valid,
        /// or an unauthorized response if authentication fails.
        /// </returns>
        /// <response code="200">Login successful, JWT token returned.</response>
        /// <response code="400">Invalid input data.</response>
        /// <response code="401">Invalid username or password.</response>
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _userManager.FindByNameAsync(dto.UserName);

            if (user == null)
                return Unauthorized("Invalid Username or Password");

            var valid = await _userManager.CheckPasswordAsync(user, dto.Password);

            if (!valid)
                return Unauthorized("Invalid Username or Password");

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.UserName!),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"]!)
            );

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token)
            });
        }
    }
}