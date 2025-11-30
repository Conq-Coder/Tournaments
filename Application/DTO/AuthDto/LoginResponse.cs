using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTO.AuthDto
{
    public class LoginResponse
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public string Role { get; set; }

        public LoginResponse(string accessToken, string refreshToken, string role)
        {
            AccessToken = accessToken;
            RefreshToken = refreshToken;
            Role = role;
        }
    }
}
