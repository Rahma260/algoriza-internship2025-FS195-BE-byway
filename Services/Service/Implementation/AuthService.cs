using Domain.DTO;
using Domain.Interfaces;
using Domain.Models;
using LMS.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Repository.DBContext;
using Services.Service.Interface;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Services.Service.Implementation
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> userManager;
        private readonly RoleManager<Role> roleManager;
        private readonly AppDBContext dbContext; 
        private readonly JWT _jwt;

        public AuthService(UserManager<User> userManager, RoleManager<Role> roleManager, AppDBContext dbContext, IOptions<JWT> jwt)
        {
            this.userManager = userManager;
            this.roleManager = roleManager;
            this.dbContext = dbContext; 
            _jwt = jwt.Value;
        }

        public async Task<AuthDto> RegisterAsync(RegisterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.UserName) || string.IsNullOrWhiteSpace(dto.Email))
                return new AuthDto { Messaget = "Username and email are required!" };

            if (await userManager.FindByEmailAsync(dto.Email) is not null)
                return new AuthDto { Messaget = "Email is already registered!" };

            if (await userManager.FindByNameAsync(dto.UserName) is not null)
                return new AuthDto { Messaget = "Username is already registered!" };

            string roleName = dto.Role switch
            {
                "1" => "Admin",
                "2" => "Student",
                _ => null
            };

            if (roleName == null)
                return new AuthDto { Messaget = "Invalid role provided! Use 1 for Admin, 2 for Student." };

            if (roleName == "Admin")
            {
                var existingAdmin = await userManager.GetUsersInRoleAsync("Admin");
                if (existingAdmin != null && existingAdmin.Any())
                    return new AuthDto { Messaget = "An Admin already exists. Only one admin can register." };
            }

            User user;

            if (roleName == "Admin")
            {
                user = new Admin
                {
                    UserName = dto.UserName,
                    Email = dto.Email,
                    FirstName = dto.FirstName,
                    LastName = dto.LastName
                };
            }
            else
            {
                user = new Student
                {
                    UserName = dto.UserName,
                    Email = dto.Email,
                    FirstName = dto.FirstName,
                    LastName = dto.LastName
                };
            }

            var result = await userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join("\n", result.Errors.Select(e => e.Description));
                return new AuthDto { Messaget = errors };
            }

            await AssignRoleToUser(user, roleName);

            var jwtSecurityToken = await CreateJwtToken(user);

            return new AuthDto
            {
                Email = dto.Email,
                ExpiresOn = jwtSecurityToken.ValidTo,
                IsAuthenticated = true,
                Roles = new List<string> { roleName },
                Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken),
                UserName = dto.UserName,
                Messaget = "Registration successful!"
            };
        }

        private async Task AssignRoleToUser(User user, string roleName)
        {
           
            var role = await roleManager.FindByNameAsync(roleName);
            if (role == null)
            {
                role = new Role { Name = roleName };
                await roleManager.CreateAsync(role);
            }

            var userRole = new IdentityUserRole<int>
            {
                UserId = user.Id,
                RoleId = role.Id
            };

            dbContext.UserRoles.Add(userRole);
            await dbContext.SaveChangesAsync();
        }

        public async Task<JwtSecurityToken> CreateJwtToken(User user)
        {
            var userClaims = await userManager.GetClaimsAsync(user);
            var roles = await userManager.GetRolesAsync(user);

            var roleClaims = roles.Select(role => new Claim("roles", role)).ToList();

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName ?? ""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? ""),
                new Claim("uid", user.Id.ToString())
            }
            .Union(userClaims)
            .Union(roleClaims);

            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

            return new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: claims,
                expires: DateTime.Now.AddDays(_jwt.DurationInDays),
                signingCredentials: signingCredentials
            );
        }

        public async Task<AuthDto> GetToken(LoginDto dto)
        {
            var auth = new AuthDto();
            var user = await userManager.FindByEmailAsync(dto.Email);
            if (user == null || !await userManager.CheckPasswordAsync(user, dto.Password))
            {
                auth.Messaget = "Email or Password is incorrect";
                return auth;
            }

            var jwtSecurityToken = await CreateJwtToken(user);
            auth.IsAuthenticated = true;
            auth.Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
            auth.UserName = user.UserName;
            auth.ExpiresOn = jwtSecurityToken.ValidTo;
            var roleList = await userManager.GetRolesAsync(user);
            auth.Roles = roleList.ToList();
            return auth;

        }
    }
}
