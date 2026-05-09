using LFTV.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LFTV.Application.DTOs
{
    public class ProgrammeDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; }

        public JourSemaine Jour { get; set; }

        [Required]
        public DateTime HeureDebut { get; set; }

        [Required]
        public DateTime HeureFin { get; set; }

        public int EmissionId { get; set; }
        public EmissionDto Emission { get; set; }

        public string ImageUrl { get; set; }
    }
}
