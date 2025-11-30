using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTO
{
    public class EventQueryParameters
    {
        public string? Type { get; set; } // competitions, championships, olympiads, tournaments
        public string? Status { get; set; } // recruiting, started, finished
        public string? Sort { get; set; } // date_publish_asc / date_publish_desc
        public int Page { get; set; }
        public int Limit { get; set; }
        public string? Search { get; set; }
    }
}
