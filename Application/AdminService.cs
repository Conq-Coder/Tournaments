using Application.Abstractions;
using Application.DTO.AdminDto;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
    public class AdminService : IAdminService
    {
        private readonly AppDbContext _db;

        public AdminService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<bool> DeleteUserByUuid(Guid uuid)
        {
          var user = await _db.Users.SingleOrDefaultAsync(u => u.Id == uuid);

            if (user != null)
            {
               _db.Users.Remove(user);
                await _db.SaveChangesAsync();
                return true;
            }

            return false;
        }

        public async Task<bool> CreateUserAsync(CreateUserRequest request)
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                Login = request.Login,
                Name = request.Name,
                GroupName = request.GroupName,
                Role = request.Role,
                PasswordHash = PasswordHasher.Hash(request.Password)
            };

            try
            {
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
                return true;

            }
            catch (Exception)
            {

            return false;
                
            }
        }
    }

}
