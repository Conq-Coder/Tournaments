using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTO
{
    public class EventsResponseDto
    {
        public int? NextPage { get; set; }
        public int? PrevPage { get; set; }
        public int Total { get; set; }
        public List<EventListItemDto> Items { get; set; } = new();
    }
}
