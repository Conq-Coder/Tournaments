using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTO.AdminDto
{
    public class CreateUserRequest
    {
        public string Login { get; set; }
        public string Name { get; set; }
        public string GroupName { get; set; }
        public string Role { get; set; }  // admin / studient
        public string Password { get; set; }
    }
}
