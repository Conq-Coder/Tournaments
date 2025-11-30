using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTO.AuthDto
{
    public class RefreshTokenResponse
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }

        public RefreshTokenResponse(string access, string refresh)
        {
            AccessToken = access;
            RefreshToken = refresh;
        }
    }
}
