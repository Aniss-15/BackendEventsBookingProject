using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace GestionEvents.Models
{
    public class Lieu
    {
        [Key]
        public int Idlieu { get; set; }
        [MaxLength(100)]
        public string Nomm { get; set; }
        [MaxLength(150)]
        public string emplacement { get; set; }

        public int? EvenementId { get; set; }

        [ForeignKey("EvenementId")]
        public Evenements Evenement { get; set; }

        public List<Zone> Zones { get; set; } 
    }
}
