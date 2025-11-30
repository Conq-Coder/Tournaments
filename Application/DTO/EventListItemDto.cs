using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTO
{
    public class EventListItemDto
    {
        public Guid Uuid { get; set; }
        public List<string> ImagePaths { get; set; } = new();
        public string Status { get; set; } = null!;
        public DateTime StartDatetime { get; set; }
        public DateTime FinishDatetime { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string EventType { get; set; } = null!;
    }
}
