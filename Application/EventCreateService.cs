using Application.Abstractions;
using Application.DTO;
using Domain.Models;
using Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
    public class EventCreateService : IEventCreateService
    {
        private readonly AppDbContext _context; // твой DbContext
        private readonly string _imagesFolder = "wwwroot/images/events";

        public EventCreateService(AppDbContext context)
        {
            _context = context;
            if (!Directory.Exists(_imagesFolder))
            {
                Directory.CreateDirectory(_imagesFolder);
            }
        }

        public async Task<bool> CreateEventAsync(CreateEventDto dto)
        {
            // Сохраняем картинки
            var imagePaths = new List<string>();
            foreach (var file in dto.Images)
            {
                if (file.Length > 0)
                {
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                    var filePath = Path.Combine(_imagesFolder, fileName);
                    using var stream = new FileStream(filePath, FileMode.Create);
                    await file.CopyToAsync(stream);
                    imagePaths.Add(fileName); // или полный путь
                }
            }

            // Создаем сущность Event
            var newEvent = new Event
            {
                Name = dto.Name,
                Description = dto.Description,
                OrganizeName = dto.OrganizeName,
                MembersType = dto.MembersType,
                EventType = dto.Type,
                StartDatetime = dto.StartDatetime,
                FinishDatetime = dto.FinishDatetime,
                EventImages = null // предполагается, что у Event есть поле List<string> Images
            };
             
        _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();

            return true;
        }
    }

}
