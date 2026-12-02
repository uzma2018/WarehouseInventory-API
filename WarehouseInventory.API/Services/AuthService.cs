using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using WarehouseInventory.API.Data;
using WarehouseInventory.API.DTOs;
using WarehouseInventory.API.Models;
using WarehouseInventory.API.Services.Results;


namespace WarehouseInventory.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _db;
        private readonly IConfiguration _config;

        public AuthService(ApplicationDbContext db,IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        public async Task<RegisterStatus> RegisterAsync(RegisterDTO registerDto)
        {
            var email = registerDto.Email.Trim().ToLowerInvariant();

            var isEmailExists = await _db.Users
                .AnyAsync(u => u.Email == email);

            if (isEmailExists)
            {
                return RegisterStatus.EmailExists;
            }

            var user = new User
            {
                Email = email,
                Name = registerDto.Name,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password),
                Role = "WarehouseStaff",
                CreatedAtUtc = DateTime.UtcNow,
            };

            try
            {
                _db.Users.Add(user);
                await _db.SaveChangesAsync();

                return RegisterStatus.Success;
            }
            catch (DbUpdateException ex) 
                  when(ex.InnerException is SqlException sqlException
                  && (sqlException.Number == 2601 ||
                     sqlException.Number == 2627))
            {
                return RegisterStatus.EmailExists;
            }

        }


        public async Task<LoginResult> LoginAsync(LoginDTO loginDto)
        {
            //1.Find user by email
            var email = loginDto.Email.Trim().ToLowerInvariant();
            var existingUser = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);

            if(existingUser == null)
            {
                return new LoginResult
                {
                    Status = LoginStatus.Unauthorized

                };
            }

            //2.Verify entered password against hash

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(
                loginDto.Password,
                existingUser.PasswordHash);

            //3.If password does not match
            if(!isPasswordValid)
            {
                return new LoginResult
                {
                    Status = LoginStatus.Unauthorized

                };
            }

            var userDto = new UserDTO
            {
                Id = existingUser.Id,
                Email = email,
                Name = existingUser.Name,
                Role = existingUser.Role,

            };

            var loginResponse = new LoginResponseDTO
            {
                Token = GenerateJWTWebToken(existingUser),
                User = userDto,
            };

            //4.Password is valid
            
            return new LoginResult
            {
                Status = LoginStatus.Success,
                LoginResponse = loginResponse

            };

        }

        public string GenerateJWTWebToken(User user)
        {
            //var jwtSettings = _config.GetSection("JwtStrings");
            //var audience = jwtSettings["Audience"];
            //var issuer = jwtSettings["Issuer"];

            var key = _config["JwtStrings:Key"] ?? throw new InvalidOperationException("JWT key is not configured.");
            var keyBytes = Convert.FromBase64String(key);
            var securityKey = new SymmetricSecurityKey(keyBytes);

            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256Signature);
            var tokenDescriptor = new SecurityTokenDescriptor()
            {
                Subject = new ClaimsIdentity(
                    [
                       new(ClaimTypes.NameIdentifier,user.Id.ToString()),
                       new(ClaimTypes.Name,user.Name),
                       new(ClaimTypes.Email,user.Email),
                       new(ClaimTypes.Role,user.Role),
                    ]),
                Audience = _config["JwtStrings:Audience"],
                Issuer = _config["JwtStrings:Issuer"],
                Expires = DateTime.UtcNow.AddMinutes(30),
                SigningCredentials = credentials

            };
            //old way to create jwt token string using JwtSecurityTokenHandler
            //var tokenHandler = new JwtSecurityTokenHandler();

            //var token = tokenHandler.CreateToken(tokenDescriptor);
            //return tokenHandler.WriteToken(token);

            //new way to create jwt token string using JsonWebTokenHandler

            var tokenHandler = new JsonWebTokenHandler();

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return token;
        }

    }
}
