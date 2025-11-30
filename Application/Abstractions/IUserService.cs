using Application.DTO.AuthDto;
using Application.DTO.ProfileDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions
{
    public interface IUserService
    {
        Task<LoginResponse> LoginAsync(string login, string password);
        Task<RefreshTokenResponse> RefreshTokenAsync(string refreshToken);
        Task LogoutAsync(Guid userId, string refreshToken);

        Task<ProfileDto> GetProfileAsync(Guid userId);
        Task UpdateNameAsync(Guid userId, string newName);
        Task UpdateAvatarAsync(Guid userId, string avatarPath);
    }

}
