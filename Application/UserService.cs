using Application.Abstractions;
using Application.DTO.AuthDto;
using Application.DTO.ProfileDto;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _db;
        private readonly ITokenService _token;

        public UserService(AppDbContext db, ITokenService token)
        {
            _db = db;
            _token = token;
        }

        public async Task<LoginResponse> LoginAsync(string login, string password)
        {
            var user = await _db.Users.FirstOrDefaultAsync(x => x.Login == login && x.IsDeleted == false);
            if (user == null) throw new Exception("Invalid credentials");

            if (!PasswordHasher.Verify(password, user.PasswordHash))
                throw new Exception("Invalid credentials");

            var access = _token.GenerateAccessToken(user);
            var refresh = _token.GenerateRefreshToken();
            await _token.SaveRefreshTokenAsync(user.Id, refresh, DateTime.UtcNow.AddDays(31));

            return new LoginResponse(access, refresh, user.Role);
        }

        public async Task<RefreshTokenResponse> RefreshTokenAsync(string refreshToken)
        {
            var token = await _db.RefreshTokens
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.Token == refreshToken && !x.Revoked);

            if (token == null || token.ExpiresAt < DateTime.UtcNow)
                throw new Exception("Invalid refresh token");

            // revoke old token
            token.Revoked = true;

            var newRefresh = _token.GenerateRefreshToken();
            await _token.SaveRefreshTokenAsync(token.UserId, newRefresh, DateTime.UtcNow.AddDays(31));

            var access = _token.GenerateAccessToken(token.User);

            await _db.SaveChangesAsync();

            return new RefreshTokenResponse(access, newRefresh);
        }

        public async Task LogoutAsync(Guid userId, string refreshToken)
        {
            var token = await _db.RefreshTokens
                .FirstOrDefaultAsync(x => x.Token == refreshToken && x.UserId == userId);

            if (token != null)
            {
                token.Revoked = true;
                await _db.SaveChangesAsync();
            }
        }

        public async Task<ProfileDto> GetProfileAsync(Guid userId)
        {
            var u = await _db.Users.FirstAsync(x => x.Id == userId);

            return new ProfileDto
            {
                Id = u.Id,
                Name = u.Name,
                Login = u.Login,
                AvatarPath = u.AvatarPath,
                GroupName = u.GroupName
            };
        }

        public async Task UpdateNameAsync(Guid userId, string newName)
        {
            var user = await _db.Users.FirstAsync(x => x.Id == userId);
            user.Name = newName;
            user.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAvatarAsync(Guid userId, string avatarPath)
        {
            var user = await _db.Users.FirstAsync(x => x.Id == userId);
            user.AvatarPath = avatarPath;
            user.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }
    }

}
