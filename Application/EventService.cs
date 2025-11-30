using Application.Abstractions;
using Application.DTO;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
    public class EventService : IEventService
    {
        private readonly AppDbContext _db;

        public EventService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<EventsResponseDto> GetEventsAsync(EventQueryParameters query)
        {
            var events = _db.Events.AsQueryable();

            // Фильтр по названию (search)
            if (!string.IsNullOrEmpty(query.Search))
            {
                events = events.Where(e => e.Name.ToLower().Contains(query.Search.ToLower()));
            }

            // Фильтр по типу
            if (!string.IsNullOrEmpty(query.Type))
            {
                events = events.Where(e => e.EventType == query.Type);
            }

            // Фильтр по статусу
            if (!string.IsNullOrEmpty(query.Status))
            {
                events = events.ToList()
                    .Where(e => EventStatusCalculator.GetStatus(e.StartDatetime, e.FinishDatetime) == query.Status)
                    .AsQueryable();
            }

            // Сортировка
            events = query.Sort switch
            {
                "date_publish_desc" => events.OrderByDescending(e => e.CreatedAt),
                _ => events.OrderBy(e => e.CreatedAt)
            };

            // Пагинация
            int total = await events.CountAsync();

            var skip = (query.Page - 1) * query.Limit;

            var result = await events
                .Skip(skip)
                .Take(query.Limit)
                .ToListAsync();

            // Формирование ответа
            var items = result.Select(e => new EventListItemDto
            {
                Uuid = e.Id,
                Name = e.Name,
                Description = e.Description,
                StartDatetime = e.StartDatetime,
                FinishDatetime = e.FinishDatetime,
                EventType = e.EventType,
                Status = EventStatusCalculator.GetStatus(e.StartDatetime, e.FinishDatetime),
             
            }).ToList();

            return new EventsResponseDto
            {
                Total = total,
                PrevPage = query.Page > 1 ? query.Page - 1 : null,
                NextPage = skip + query.Limit < total ? query.Page + 1 : null,
                Items = items
            };
        }
    }
}
