using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace GestionEvents.Models
{
    public class Reservation
    {
        [Key]
        public int IdRes { get; set; }
        public int? id { get; set; }
        public int? ZoneID { get; set; }
        public int? SiegeID { get; set; }
        public int? EventID { get; set; }
        public int NumeroS { get; set; }
        // Navigation properties
        public User User { get; set; }
        public Zone Zone { get; set; }
        public Siege Siege { get; set; }
        public Evenements evenement { get; set; }
    }
}
