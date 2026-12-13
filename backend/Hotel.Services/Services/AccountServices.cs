using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Hotel.Domain.Entities;
using Hotel.Services.Dtos.Account;
using Hotel.Services.Interfaces;
using Hotel.Services.ResultPattern;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Hotel.Services.Services
{
    /// <summary>
    /// Signing in and signing up. A password that does not match must fail here: the check is a guard
    /// clause, not a warning, because everything downstream trusts the token this method issues.
    /// </summary>
    public class AccountServices(UserManager<AppUser> userManager, IConfiguration configuration) : IAccountServices
    {
        private const string GuestRole = "Guest";

        public async Task<ResultT<UserResponseDto?>> LoginAsync(LoginRequestDto requestDto)
        {
            var user = await userManager.FindByEmailAsync(requestDto.Email);
            if (user is null) return ResultT<UserResponseDto?>.Failure(new Error(ErrorCode.Unauthorized, "Email or password is not correct."));

            var passwordMatches = await userManager.CheckPasswordAsync(user, requestDto.Password);
            if (!passwordMatches) return ResultT<UserResponseDto?>.Failure(new Error(ErrorCode.Unauthorized, "Email or password is not correct."));

            return ResultT<UserResponseDto?>.Success(await BuildResponseAsync(user));
        }

        public async Task<ResultT<UserResponseDto?>> RegisterAsync(RegisterRequestDto requestDto)
        {
            var user = new AppUser
            {
                FirstName = requestDto.FirstName,
                LastName = requestDto.LastName,
                UserName = requestDto.UserName,
                Email = requestDto.Email,
                PhoneNumber = requestDto.PhoneNumber,
            };

            var created = await userManager.CreateAsync(user, requestDto.Password);
            if (!created.Succeeded)
                return ResultT<UserResponseDto?>.Failure(new Error(ErrorCode.InvalidData,
                    string.Join(" ", created.Errors.Select(e => e.Description))));

            await userManager.AddToRoleAsync(user, GuestRole);

            return ResultT<UserResponseDto?>.Success(await BuildResponseAsync(user));
        }

        private async Task<UserResponseDto> BuildResponseAsync(AppUser user)
        {
            var roles = await userManager.GetRolesAsync(user);
            return new UserResponseDto
            {
                Username = user.UserName!,
                Email = user.Email!,
                Role = roles.FirstOrDefault(),
                Token = GenerateToken(user, roles)
            };
        }

        private string GenerateToken(AppUser user, IEnumerable<string> roles)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.GivenName, user.UserName!),
                new(ClaimTypes.Email, user.Email!),
            };
            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddDays(configuration.GetValue("Jwt:ExpirationDays", 2)),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
