using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTO
{
    public class CreateEventDto
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public string OrganizeName { get; set; }

        [Required]
        public string MembersType { get; set; }

        [Required]
        public string Type { get; set; }

        [Required]
        public DateTime StartDatetime { get; set; }

        [Required]
        public DateTime FinishDatetime { get; set; }

        public List<IFormFile> Images { get; set; } = new List<IFormFile>();
    }

}
