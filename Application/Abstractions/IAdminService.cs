using Application.DTO.AdminDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions
{

    public interface IAdminService
    {
        Task<bool> DeleteUserByUuid(Guid uuid);
        Task<bool> CreateUserAsync(CreateUserRequest request);
    }

}
