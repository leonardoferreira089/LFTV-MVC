using LFTV.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LFTV.Application.DTOs
{
    public class EmissionDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; }

        public TypeEmission Type { get; set; }

        [Url]
        public string LienEpisode { get; set; }

        public string ImageUrl { get; set; }
    }
}
