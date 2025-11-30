using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTO.ProfileDto
{
    public class ProfileDto
    {
        public Guid Id { get; set; }
        public string Login { get; set; }
        public string Name { get; set; }
        public string AvatarPath { get; set; }
        public string GroupName { get; set; }
    }
}
