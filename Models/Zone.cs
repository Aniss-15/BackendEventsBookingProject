using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace GestionEvents.Models
{
    public class Zone
    {   [Key]
        public int IdZone { get; set; }
        public string nomZone { get; set; }
        public string description { get; set; }
        public decimal prix { get; set; }

        public int? Idlieu { get; set; }
        [ForeignKey("Idlieu")]
        public Lieu Lieux { get; set; }

       public List<Siege> sieges { get; set; } 
    }
}
